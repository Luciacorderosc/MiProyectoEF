using Microsoft.EntityFrameworkCore;
using MiProyectoEF.Data;
using MiProyectoEF.Models;
using MiProyectoEF.Repositories.Implementations;
using MiProyectoEF.Repositories.Interfaces;
using MiProyectoEF.Services.Implementations;
using MiProyectoEF.Services.Interfaces;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IProductoService, ProductoService>();

builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();

builder.Services.AddControllersWithViews();
builder.Services.AddAuthorization();

builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<IPedidoService, PedidoService>();




var app = builder.Build();




using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!context.Categorias.Any())
    {
        context.Categorias.AddRange(
            new Categoria { Name = "Electrónica" },
            new Categoria { Name = "Ropa" },
            new Categoria { Name = "Alimentación" }
        );

        context.SaveChanges();
    }
}








if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();