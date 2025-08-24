namespace ShopEaseApp.WebApi.MiddleWares
{
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseMaintenaceMode(this IApplicationBuilder app)
        {
            return app.UseMiddleware<MaintenanceMiddleWare>();
        }
    }
}
