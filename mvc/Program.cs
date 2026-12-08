using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RestaurangLunaMvc.Data;
using RestaurangLunaMvc.Filter;
using RestaurangLunaMvc.Middlewere;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RestaurangLunaMvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<RestaurangLunaMvcContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("RestaurangLunaMvcContext") ?? throw new InvalidOperationException("Connection string 'RestaurangLunaMvcContext' not found.")));


            // Add services to the container.
            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add<ApiErrorFilter>();
            })
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());

                     options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                     options.JsonSerializerOptions.Converters.Add(
                        new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                });


            builder.Services.AddHttpClient("LunaApi", client =>
            {
                client.BaseAddress = new Uri("https://localhost:7013/api/");
            }).ConfigurePrimaryHttpMessageHandler(() =>
            {
                return new HttpClientHandler()
                {
                    UseCookies = true,
                    CookieContainer = new CookieContainer()
                };
            });

            builder.Services.AddHttpClient();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();


            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
