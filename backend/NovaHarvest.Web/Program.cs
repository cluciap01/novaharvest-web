
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

app.UseRequestLocalization("es-ES");

app.UseStaticFiles();

app.MapRazorPages();

app.Run();
