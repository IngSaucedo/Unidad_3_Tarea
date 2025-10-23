using Unidad_3_Tarea.Services;
using Unidad_3_Tarea.Models.Entities;
using Unidad_3_Tarea.Repositories;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMvc();

builder.Services.AddDbContext<AnimalesContext>();
builder.Services.AddScoped<ClaseService>();
builder.Services.AddScoped(typeof(Repository<>),typeof(Repository<>));
var app = builder.Build();
app.UseStaticFiles();
app.MapDefaultControllerRoute();

app.Run();
