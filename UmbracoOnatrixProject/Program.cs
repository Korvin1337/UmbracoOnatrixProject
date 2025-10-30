WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.CreateUmbracoBuilder()
    .AddBackOffice()
    .AddWebsite()
    .AddComposers()
    .Build();

WebApplication app = builder.Build();

await app.BootUmbracoAsync();

app.UseHttpsRedirection();

// Ensure required directories exist
var requiredPaths = new[]
{
    Path.Combine(app.Environment.WebRootPath, "media"),
    Path.Combine(app.Environment.ContentRootPath, "App_Data", "TEMP"),
    Path.Combine(app.Environment.ContentRootPath, "umbraco", "Data")
};

foreach (var path in requiredPaths)
{
    if (!Directory.Exists(path))
    {
        try
        {
            Directory.CreateDirectory(path);
            app.Logger.LogInformation("Created required directory: {Path}", path);
        }
        catch (Exception ex)
        {
            app.Logger.LogError(ex, "Failed to create directory: {Path}", path);
        }
    }
}

app.UseUmbraco()
    .WithMiddleware(u =>
    {
        u.UseBackOffice();
        u.UseWebsite();
    })
    .WithEndpoints(u =>
    {
        u.UseBackOfficeEndpoints();
        u.UseWebsiteEndpoints();
    });

await app.RunAsync();

/* Claude AI update my Program for Azure Support */