using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PriceMon.Infrastructure.Data;
using PriceMon.Scraper.Dateks;
using PriceMon.Scraper.Salidzini;

namespace PriceMon.Worker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddDbContext<ApplicationDbContext>(options =>
                        options.UseSqlServer(hostContext.Configuration.GetConnectionString("DefaultConnection")));
                    services.AddSingleton<DateksScraper>();
                    services.AddSingleton<SalidziniScraper>();
                    services.AddHostedService<Worker>();
                });
    }
}
