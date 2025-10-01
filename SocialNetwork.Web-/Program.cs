using Microsoft.EntityFrameworkCore;
using SocialNetwork.Identity.Register;
using SocialNetwork.IOC.Dependencies.Entities;
using SocialNetwork.IOC.Dependencies.Infraestructure;
using SocialNetwork.Persistance.Context;
using SocialNetwork.Web.Helpers.perfil.Base;
using SocialNetwork.Web.Helpers.Perfil;
using SocialNetwork.Web.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//Contexto
builder.Services.AddDbContext<SocialNetworkContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("SocialNetworkDB")));

//Injection de dependencias de las entidades
builder.Services.AllEntitiesDependecies();

//Dependecias de la infraestructura
builder.Services.EmailDependencyInjection(builder.Configuration);

// Dependecias de Identity
builder.Services.AddIdentityLayer(builder.Configuration);

builder.Services.AddIdentityService();

builder.Services.AddScoped<LoginAuthorize>();
builder.Services.AddScoped<ValidateUserSesion>();
builder.Services.AddScoped<PerfilHelper>();
builder.Services.AddScoped<LoadPhoto>();

builder.Services.AddSession();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.RunIdentitySeeds();
}

app.UseSession();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Usuarios}/{action=Home}/{id?}");

await app.RunAsync();
