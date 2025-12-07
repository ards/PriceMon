using HtmlAgilityPack;
using PriceMon.Core.Entities;
using PriceMon.Scraper.Scrapers;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;

namespace PriceMon.Scraper.Dateks
{
    public class DateksScraper : IScraper
    {
        private readonly HttpClient _httpClient;

        public DateksScraper()
        {
            _httpClient = new HttpClient();
        }

        public async Task<Product> ScrapeProduct(string url)
        {
            var response = await _httpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();

            var htmlDocument = new HtmlDocument();
            htmlDocument.LoadHtml(content);

            var productName = htmlDocument.DocumentNode.SelectSingleNode("//h1").InnerText.Trim();
            var priceString = htmlDocument.DocumentNode.SelectSingleNode("//div[contains(@class, 'price-lg')]")?.InnerText.Replace("€", "").Trim();
            if (string.IsNullOrEmpty(priceString))
            {
                // Handle the case where the price is not found
                return null;
            }
            var price = decimal.Parse(priceString, new CultureInfo("lv-LV"));
            var imageUrl = htmlDocument.DocumentNode.SelectSingleNode("//img[contains(@class, 'img-fluid')]").GetAttributeValue("src", "");

            var product = new Product
            {
                Name = productName,
                ImageUrl = imageUrl,
                PriceHistory = new System.Collections.Generic.List<PriceRecord>
                {
                    new PriceRecord
                    {
                        Price = price,
                        Timestamp = System.DateTime.UtcNow,
                        Url = url
                    }
                }
            };

            return product;
        }
    }
}
