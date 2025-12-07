using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PriceMon.Infrastructure.Data;
using PriceMon.Scraper.Dateks;
using PriceMon.Scraper.Salidzini;

namespace PriceMon.Worker
{
    public class Worker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly DateksScraper _dateksScraper;
        private readonly SalidziniScraper _salidziniScraper;

        public Worker(IServiceProvider serviceProvider, DateksScraper dateksScraper, SalidziniScraper salidziniScraper)
        {
            _serviceProvider = serviceProvider;
            _dateksScraper = dateksScraper;
            _salidziniScraper = salidziniScraper;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    var productUrl = "https://www.dateks.lv/cenas/atmina-ram/250763-g-skill-aegis-ddr3-8gb-1600mhz-cl11-kit-of-2";
                    var existingProduct = await dbContext.Products.FirstOrDefaultAsync(p => p.PriceHistory.Any(ph => ph.Url == productUrl), stoppingToken);

                    if (existingProduct != null)
                    {
                        var newPriceRecord = await _salidziniScraper.ScrapeBestPrice(existingProduct.Name);
                        if (newPriceRecord != null)
                        {
                            existingProduct.PriceHistory.Add(newPriceRecord);
                        }
                    }
                    else
                    {
                        var product = await _dateksScraper.ScrapeProduct(productUrl);
                        if (product != null)
                        {
                            dbContext.Products.Add(product);
                        }
                    }

                    await dbContext.SaveChangesAsync(stoppingToken);
                }

                await Task.Delay(TimeSpan.FromHours(12), stoppingToken);
            }
        }
    }
}
