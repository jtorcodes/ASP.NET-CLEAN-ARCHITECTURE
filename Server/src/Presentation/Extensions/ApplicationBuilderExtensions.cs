using Server.Presentation.Middleware;

namespace Server.Presentation.Extensions;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UsePresentationPipeline(this IApplicationBuilder app)
    {
        app.UseMiddleware<GlobalExceptionMiddleware>();
        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseEndpoints(endpoints => endpoints.MapControllers());

        return app;
    }
}