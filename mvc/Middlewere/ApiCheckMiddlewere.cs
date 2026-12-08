namespace RestaurangLunaMvc.Middlewere
{
    public class ApiCheckMiddlewere
    {
        private readonly RequestDelegate _next;
        private readonly IHttpClientFactory _httpClientFactory;

        public ApiCheckMiddlewere(RequestDelegate next, IHttpClientFactory clientFactory)
        {
            _next = next;
            _httpClientFactory = clientFactory;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path.StartsWithSegments("/Home") || context.Request.Path == "/")
            {
                await _next(context);
                return;
            }

            var isApiRunnig = await CheckApiAsync();

            if (isApiRunnig)
            {
                context.Response.Redirect("/Home/Index");
                return;
            }

            await _next(context);
        }
        private async Task<bool> CheckApiAsync()
        {
            try
            {
                using var client = _httpClientFactory.CreateClient("LunaApi");
                client.Timeout = TimeSpan.FromSeconds(3);

                var response = await client.GetAsync("");
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
    
}
