using Dockweave.API.Hubs;

namespace Dockweave.API.Extensions;

public static class ApiApplicationBuilderExtensions
{
    public static WebApplication UseDockweavePipeline(this WebApplication app)
    {
        app.UseForwardedHeaders();
        app.UseExceptionHandler();
        app.UseStatusCodePages();

        app.UseRouting();
        app.UseCors(ApiServiceCollectionExtensions.CorsPolicyName);
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Dockweave API v1"));
            app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
        }

        app.MapControllers();
        app.MapHub<NotificationsHub>(ApiServiceCollectionExtensions.HubPath);

        return app;
    }
}
