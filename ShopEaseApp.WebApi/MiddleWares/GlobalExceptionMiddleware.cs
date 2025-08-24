namespace ShopEaseApp.WebApi.MiddleWares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IHostEnvironment env) 
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Global exception yakalandı.");

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = 500;

                var errorResponse = new
                {
                    StatusCode = 500,
                    Message = "Bir hata oluştu, lütfen daha sonra tekrar deneyiniz.",
                    Detail = _env.IsDevelopment() ? ex.ToString() : null
                };

                await context.Response.WriteAsJsonAsync(errorResponse);
            }
        }
    }
}
