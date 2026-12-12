using CarBook.Application.Exceptions;

namespace CarBook.WebApi.Middlewares
{
    // Handler'lardan çıkan "beklenen" hataları doğru HTTP koduna çeviriyor.
    // Bu olmadan her hata 500 olarak dönüyordu ve istemci neyin yanlış gittiğini anlayamıyordu.
    //   KeyNotFoundException -> 404 (kayıt yok)
    //   BusinessException    -> 400 (iş kuralı ihlali)
    // Diğer hatalara dokunulmuyor; onlar gerçekten 500.
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (KeyNotFoundException ex)
            {
                await WriteAsync(context, StatusCodes.Status404NotFound, ex.Message);
            }
            catch (BusinessException ex)
            {
                await WriteAsync(context, StatusCodes.Status400BadRequest, ex.Message);
            }
        }

        private static async Task WriteAsync(HttpContext context, int statusCode, string message)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync(message);
        }
    }
}
