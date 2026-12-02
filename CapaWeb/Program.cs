using CapaDatos;
using CapaNegocio;
using Microsoft.AspNetCore.Authentication.Cookies;

bool preparar = args.Contains("--preparar-usuarios");
var builder = WebApplication.CreateBuilder(args.Where(arg => arg != "--preparar-usuarios").ToArray());
string cadena = builder.Configuration.GetConnectionString("ConexionDB")
    ?? throw new InvalidOperationException("Configura ConnectionStrings__ConexionDB.");
Conexion.Configurar(cadena);
if (preparar)
{
    new UsuarioService().Preparar(builder.Configuration.GetValue<bool>("Demostracion"));
    Console.WriteLine("Tabla de usuarios preparada.");
    return;
}

builder.Services.AddRazorPages();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(opciones =>
{
    opciones.LoginPath = "/Cuenta/Login";
    opciones.Cookie.HttpOnly = true;
    opciones.Events.OnRedirectToAccessDenied = contexto =>
    {
        contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
        return contexto.Response.WriteAsync("Acceso denegado");
    };
});
builder.Services.AddAuthorization();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<RutaService>();
builder.Services.AddScoped<ChoferService>();
builder.Services.AddScoped<AutobusService>();
builder.Services.AddScoped<AsignacionService>();

var app = builder.Build();
if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Error");
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
var identificadorQA = Environment.GetEnvironmentVariable("AUTOBUSES_QA_INSTANCIA");
if (Guid.TryParseExact(identificadorQA, "N", out _))
    app.MapGet("/_qa/instancia/{id}", (string id) => id == identificadorQA ? Results.NoContent() : Results.NotFound());
app.Run();
