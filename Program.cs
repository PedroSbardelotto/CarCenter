using Microsoft.EntityFrameworkCore;
using CarCenter.Data;

var builder = WebApplication.CreateBuilder(args);

// Adicionar a string de conexão e o DbContext
builder.Services.AddDbContext<CarCenterContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CarCenterContext")));

// Adicionar serviços ao container.
builder.Services.AddControllersWithViews();

// ESTA LINHA SÓ PODE EXISTIR UMA VEZ!
var app = builder.Build();

// Configurar o pipeline de requisições HTTP.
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