using Microsoft.EntityFrameworkCore;
using StudentManager.Data;
using StudentManager.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services (injection de dépendances) ----------

// Active les Controllers + Views (MVC)
builder.Services.AddControllersWithViews();

// Configure EF Core : on indique le DbContext et la chaîne de connexion
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Enregistre notre service métier pour manipuler les students
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

// ---------- Middleware pipeline ----------

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // wwwroot

app.UseRouting();

app.UseAuthorization();

// Route par défaut : /{controller=Home}/{action=Index}/{id?}
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();