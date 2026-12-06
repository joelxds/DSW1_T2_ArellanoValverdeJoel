using DSW1_T2_ArellanoValverdeJoel.Repositories;
using DSW1_T2_ArellanoValverdeJoel.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IVehiculoServices, VehiculoServices>();
builder.Services.AddScoped<IVehiculoRepository, VehiculoRepository>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Vehiculo}/{action=Index}/{id?}");

app.Run();
