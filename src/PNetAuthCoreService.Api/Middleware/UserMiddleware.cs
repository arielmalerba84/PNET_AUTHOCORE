namespace PNetAuthCoreService.Api.Middleware
{
    public class UserMiddleware
    {
        private readonly RequestDelegate _next;

        public UserMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Verificar si el header con el email está presente
            if (context.Request.Headers.TryGetValue("X-User-Email", out var emailHeader))
            {
                // Guardar el email en Items para que esté disponible en el request
                context.Items["UserEmail"] = emailHeader.ToString();
            }
            else
            {
                // Si no viene el header, puedes manejarlo como prefieras
                context.Items["UserEmail"] = "System"; // o null, según tu lógica
            }

            await _next(context);
        }
    }
}
