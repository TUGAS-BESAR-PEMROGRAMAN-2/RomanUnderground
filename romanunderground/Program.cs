using romanunderground.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// 1. Service Database (Agar bisa konek MongoDB)
builder.Services.AddSingleton<FighterService>();

// 2. Service Session (Agar bisa Login & Logout)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Login valid 30 menit
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 3. Service Akses HTTP (INI SOLUSI ERRORNYA!)
// Wajib ada karena _Layout.cshtml butuh akses ke data user yang sedang login
builder.Services.AddHttpContextAccessor();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// 4. Aktifkan Session (Wajib ditaruh sebelum MapControllerRoute)
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();