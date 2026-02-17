using Serilog;
using System.Net;

namespace BlazorDemoWithApi.ApiData.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next) => _next = next;
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "", context.Request.Path);
                context.Response.Redirect(context.Request.Path+context.Request.QueryString);
            
            }
        }

                //public async Task InvokeAsync(HttpContext context)
                //{
                //    try
                //    {
                //        await _next(context);
                //    }
                //    catch (Exception ex)
                //    {
                //        // Get date for folder/file
                //        var logDate = DateTime.Now;
                //        var logFolder = Path.Combine("Logs", logDate.ToString("yyyy")+ logDate.ToString("MM")+ logDate.ToString("dd"));
                //        Directory.CreateDirectory(logFolder); // Create folder if it doesn't exist

                //        var logFile = Path.Combine(logFolder, logDate.ToString("dd-MM-yyyy") + ".txt");

                //        // Configure Serilog to write to this file
                //        var logger = new LoggerConfiguration()
                //            .Enrich.FromLogContext()
                //            .WriteTo.File(
                //                path: logFile,
                //                outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}",
                //                rollingInterval: RollingInterval.Infinite,
                //                shared: true,
                //                flushToDiskInterval: TimeSpan.FromSeconds(1)
                //            )
                //            .CreateLogger();

                //        logger.Error(ex, "Unhandled exception occurred");

                //        // Optional: return JSON to client
                //        context.Response.StatusCode = 500;
                //        context.Response.ContentType = "application/json";
                //        await context.Response.WriteAsJsonAsync(new
                //        {
                //            status = 500,
                //            message = ex.Message
                //        });
                //    }
                //}
            }
}
