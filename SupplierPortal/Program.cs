using Microsoft.AspNetCore.Identity;
using System.Globalization;
using SupplierPortal.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
// Add services to the container.
builder.Services.AddServerSideBlazor(options =>
{
    options.DetailedErrors = true;
});

builder.Services.AddAditionalServices(builder);
builder.Services.AddRadzenServices();
builder.Services.AddRazorServices();
builder.Services.AddDataBase();
builder.Services.AddSapServices();
builder.Services.AddCoreServices();
builder.Services.AddEmailService();
builder.Services.AddPacService();
builder.Services.AddBlobStoragesService();
builder.Services.AddBlazoredLocalStorage();
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("es-MX");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("es-MX");
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// CAPA 1 DE SEGURIDAD: Security Headers HTTP
// Protege contra XSS, Clickjacking, MIME sniffing, etc.
app.UseSecurityHeaders();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.UseSession();
app.Run();
