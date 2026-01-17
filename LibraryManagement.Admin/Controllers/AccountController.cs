using LibraryManagement.Admin.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LibraryManagement.Admin.Controllers
{
    public class AccountController : BaseController
    {
        public AccountController(IHttpClientFactory httpClientFactory) 
            : base(httpClientFactory)
        {
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            // Nếu đã đăng nhập rồi → redirect về Home
            if (IsAuthenticated())
                return RedirectToAction("Index", "Home");

            // Luôn truyền model để tránh null trong view
            return View(new LoginViewModel());
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var client = _httpClientFactory.CreateClient("LibraryApi");

                // Gọi API Login
                var response = await client.PostAsJsonAsync("/api/Auth/login", model);

                if (response.IsSuccessStatusCode)
                {
                    // Đọc response
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var loginResponse = JsonSerializer.Deserialize<LoginResponseViewModel>(
                        jsonString,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (loginResponse != null && !string.IsNullOrEmpty(loginResponse.Token))
                    {
                        // Lưu thông tin vào Session
                        HttpContext.Session.SetString("JWToken", loginResponse.Token);
                        HttpContext.Session.SetString("Username", loginResponse.Username);
                        HttpContext.Session.SetString("UserRoles",
                            JsonSerializer.Serialize(loginResponse.Roles));

                        TempData["SuccessMessage"] = $"Chào mừng {loginResponse.Username}!";
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Phản hồi đăng nhập không hợp lệ.");
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", $"Đăng nhập thất bại! {errorContent}");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Lỗi kết nối API: {ex.Message}");
            }

            return View(model);
        }

        // Định nghĩa đúng LoginResponseViewModel
        public class LoginResponseViewModel
        {
            public string Token { get; set; }
            public string Username { get; set; }
            public List<string> Roles { get; set; }
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            // Xóa toàn bộ Session
            HttpContext.Session.Clear();

            TempData["InfoMessage"] = "Đã đăng xuất thành công!";
            return RedirectToAction("Login");
        }

        // GET: /Account/AccessDenied
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
