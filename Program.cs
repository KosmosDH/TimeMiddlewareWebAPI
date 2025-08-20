using TimeMiddlewareWebAPI.Middleware;

namespace TimeMiddlewareWebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();

            var app = builder.Build();

            app.UseMiddleware<ResponseTimeMiddleware>();

            app.MapControllers();

            app.Run();
        }
    }
}
