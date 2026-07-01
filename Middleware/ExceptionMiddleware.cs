namespace HIMS.Middleware
{
    public class ExceptionMiddleware
    {
        public readonly RequestDelegate Next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            Next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await Next(context);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";
                var response = new
                {
                    message = ex.Message,
                };

                await context.Response.WriteAsJsonAsync(response);
            }
        }
    }
}
