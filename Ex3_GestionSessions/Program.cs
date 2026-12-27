var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// 1. Configuration du cache mémoire et du service de session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

// 2. Middleware de session avant le routage des endpoints (MapControllerRoute)
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=EspaceClient}/{action=Index}/{id?}");

app.Run();
