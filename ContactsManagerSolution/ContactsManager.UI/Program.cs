
using Serilog;
using CRUDExample.StartUpExtensions;
using CRUDExample.middleware;

var builder = WebApplication.CreateBuilder(args);


//Serilog
builder.Host.UseSerilog((HostBuilderContext context, IServiceProvider serivces, LoggerConfiguration
    loggerConfiguration) =>
{
    //read configuration settings from buit in Iconfiguration
    loggerConfiguration.ReadFrom.Configuration(context.Configuration)

    //read current app's serivces and make them available to serilog for dependency injection
    .ReadFrom.Services(serivces);   
});

builder.Services.ConfigureServices(builder.Configuration, builder.Environment);

var app = builder.Build();

//built in middleware 
app.UseExceptionHandler("/Error");

app.UseExceptionHandlingMiddleware();

if (builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
//HTTP strict transport security
app.UseHsts();
app.UseHttpsRedirection();
app.UseSerilogRequestLogging();

app.UseHttpLogging();

if (builder.Environment.IsEnvironment("Test") == false)
    Rotativa.AspNetCore.RotativaConfiguration.Setup("wwwroot", wkhtmltopdfRelativePath: "Rotativa");

app.UseStaticFiles();
app.UseRouting();  // Identifying action method based route
app.UseAuthentication(); //Reading Identity Cookies
app.UseAuthorization(); //validates access permission per user
app.MapControllers(); // executed filter pipeline (action + filters)
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "area",
        pattern:"{area:exists}/{controller=Home}/{action=Index}"
        );
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller}/{action}"
        );
});
app.Run();

public partial class Program
{

}