using ShopEaseApp.Business.Operations.Settings;

namespace ShopEaseApp.WebApi.MiddleWares
{
    public class MaintenanceMiddleWare
    {
        private readonly RequestDelegate _next;
       
        public MaintenanceMiddleWare(RequestDelegate next)
        {
            _next = next;   
            
        }
        public async Task Invoke(HttpContext context)
        {
            var settingService=context.RequestServices.GetRequiredService<ISettingService>();
            bool maintenance = settingService.GetMaintenanceState();
            if(context.Request.Path.StartsWithSegments("/api/Auth/Login")|| context.Request.Path.StartsWithSegments("/api/Settings"))
            {
                await _next(context);
                return;
            }
            if (maintenance)
            {
                await context.Response.WriteAsync("Şu anda hizmet verememekteyiz");
            }
            else
            {
                await _next(context);
            }
        }
    }
}
