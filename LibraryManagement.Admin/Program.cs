var builder = WebApplication.CreateBuilder(args);

// 1. Đọc API Base URL từ config
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"];

// 2. Đăng ký HttpClient
builder.Services.AddHttpClient("LibraryApi", client =>
{
    client.BaseAddress = new Uri("http://localhost:5120");
    client.Timeout = TimeSpan.FromSeconds(30);
});

// 3. Cấu hình Session (để lưu JWT Token)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 4. Đăng ký MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 5. Middleware Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // Bật Session (PHẢI đặt trước Authorization)

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();