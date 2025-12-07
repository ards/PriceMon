using PriceMon.Core.Entities;
using System.Threading.Tasks;

namespace PriceMon.Scraper.Scrapers
{
    public interface IScraper
    {
        Task<Product> ScrapeProduct(string url);
    }
}
