using System.Net;
using System.Text.Json;

namespace ECommerce.Api.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        public ExceptionMiddleware(RequestDelegate next) => _next = next;


        public async Task InvokeAsync(HttpContext context)
        {
            try { await _next(context); }
            catch (UnauthorizedAccessException ex) { await WriteProblem(context, (int)HttpStatusCode.Unauthorized, ex.Message); }
            catch (InvalidOperationException ex) { await WriteProblem(context, (int)HttpStatusCode.Conflict, ex.Message); }
            catch (KeyNotFoundException ex) { await WriteProblem(context, (int)HttpStatusCode.NotFound, ex.Message); }
            catch (Exception ex) { await WriteProblem(context, (int)HttpStatusCode.InternalServerError, ex.Message); }
        }


        private static Task WriteProblem(HttpContext ctx, int status, string message)
        {
            ctx.Response.ContentType = "application/problem+json";
            ctx.Response.StatusCode = status;
            var payload = new { title = "Error", status, detail = message, instance = ctx.Request.Path };
            return ctx.Response.WriteAsync(JsonSerializer.Serialize(payload));
        }
    }
}
