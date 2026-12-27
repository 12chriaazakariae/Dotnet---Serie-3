using GestionEtudiants.Services;

var builder = WebApplication.CreateBuilder(args);

// Enregistrement des services MVC et injection de dépendances
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IMessageService, MessageService>();

var app = builder.Build();

// Configuration du pipeline HTTP (middlewares dans l'ordre)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
