using Mangako.Components;
using Mangako.Data;
using Mangako.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ✨ CONFIGURACIÓN DE BASE DE DATOS ✨
builder.Services.AddDbContext<MangakoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ✨ REGISTRAR SERVICIOS ✨
builder.Services.AddScoped<PublicacionService>();
builder.Services.AddScoped<CategoriaService>();
builder.Services.AddScoped<ComentarioService>(); // 👈 NUEVO

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();