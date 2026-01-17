using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

namespace LibraryManagement.Admin.Controllers
{
    public class BaseController : Controller
    {
        protected readonly IHttpClientFactory _httpClientFactory;

        public BaseController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Tạo HttpClient và tự động gắn JWT token từ Session
        /// </summary>
        protected HttpClient CreateAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient("LibraryApi");
            
            // Lấy token từ Session
            var token = HttpContext.Session.GetString("JWToken");
            
            // Gắn token vào header nếu có
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", token);
            }
            
            return client;
        }

        /// <summary>
        /// Kiểm tra user đã đăng nhập chưa
        /// </summary>
        protected bool IsAuthenticated()
        {
            var token = HttpContext.Session.GetString("JWToken");
            return !string.IsNullOrEmpty(token);
        }

        /// <summary>
        /// Lấy username từ Session
        /// </summary>
        protected string? GetCurrentUsername()
        {
            return HttpContext.Session.GetString("Username");
        }

        /// <summary>
        /// Lấy roles từ Session
        /// </summary>
        protected List<string> GetCurrentUserRoles()
        {
            var rolesJson = HttpContext.Session.GetString("UserRoles");
            if (string.IsNullOrEmpty(rolesJson))
                return new List<string>();
            
            return System.Text.Json.JsonSerializer.Deserialize<List<string>>(rolesJson) 
                   ?? new List<string>();
        }

        /// <summary>
        /// Kiểm tra user có role cụ thể không
        /// </summary>
        protected bool HasRole(string role)
        {
            var roles = GetCurrentUserRoles();
            return roles.Contains(role);
        }
    }
}