using LibraryManagement.Admin.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LibraryManagement.Admin.Controllers
{
    public class CategoriesController : BaseController
    {
        public CategoriesController(IHttpClientFactory httpClientFactory) 
            : base(httpClientFactory)
        {
        }

        // GET: Categories
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = CreateAuthorizedClient();
                var response = await client.GetAsync("/api/Categories");

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var categories = JsonSerializer.Deserialize<List<CategoryViewModel>>(
                        jsonString, 
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    // Truyền thông tin role để View biết hiển thị nút gì
                    ViewBag.IsAdmin = HasRole("Admin");
                    
                    return View(categories ?? new List<CategoryViewModel>());
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return RedirectToAction("Login", "Account");
                }
                
                ViewBag.ErrorMessage = "Không thể tải dữ liệu từ API";
                return View(new List<CategoryViewModel>());
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi: {ex.Message}";
                return View(new List<CategoryViewModel>());
            }
        }

        // GET: Categories/Create
        public IActionResult Create()
        {
            // Kiểm tra quyền
            if (!HasRole("Admin"))
                return RedirectToAction("AccessDenied", "Account");
            
            return View();
        }

        // POST: Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryViewModel model)
        {
            if (!HasRole("Admin"))
                return RedirectToAction("AccessDenied", "Account");

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var client = CreateAuthorizedClient();
                var response = await client.PostAsJsonAsync("/api/Categories", model);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Thêm thể loại thành công!";
                    return RedirectToAction(nameof(Index));
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return RedirectToAction("Login", "Account");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    return RedirectToAction("AccessDenied", "Account");
                }
                
                var errorContent = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"Lỗi: {errorContent}");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Lỗi: {ex.Message}");
            }

            return View(model);
        }

        // GET: Categories/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (!HasRole("Admin"))
                return RedirectToAction("AccessDenied", "Account");

            try
            {
                var client = CreateAuthorizedClient();
                var response = await client.GetAsync($"/api/Categories/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var category = JsonSerializer.Deserialize<CategoryViewModel>(
                        jsonString, 
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    return View(category);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy thể loại!";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryViewModel model)
        {
            if (!HasRole("Admin"))
                return RedirectToAction("AccessDenied", "Account");

            if (id != model.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var client = CreateAuthorizedClient();
                var response = await client.PutAsJsonAsync($"/api/Categories/{id}", model);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Cập nhật thể loại thành công!";
                    return RedirectToAction(nameof(Index));
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    return RedirectToAction("AccessDenied", "Account");
                }
                
                var errorContent = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"Lỗi: {errorContent}");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Lỗi: {ex.Message}");
            }

            return View(model);
        }

        // GET: Categories/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (!HasRole("Admin"))
                return RedirectToAction("AccessDenied", "Account");

            try
            {
                var client = CreateAuthorizedClient();
                var response = await client.DeleteAsync($"/api/Categories/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Xóa thể loại thành công!";
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    TempData["ErrorMessage"] = "Không thể xóa thể loại đang có sách!";
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    return RedirectToAction("AccessDenied", "Account");
                }
                else
                {
                    TempData["ErrorMessage"] = "Xóa thất bại!";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}