using HtmlAgilityPack;
using PriceMon.Core.Entities;
using PriceMon.Scraper.Scrapers;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;

namespace PriceMon.Scraper.Salidzini
{
    public class SalidziniScraper
    {
        private readonly HttpClient _httpClient;

        public SalidziniScraper()
        {
            _httpClient = new HttpClient();
        }

        public async Task<PriceRecord> ScrapeBestPrice(string productName)
        {
            var searchUrl = $"https://salidzini.lv/cena?q={productName}";
            var response = await _httpClient.GetAsync(searchUrl);
            var content = await response.Content.ReadAsStringAsync();

            var htmlDocument = new HtmlDocument();
            htmlDocument.LoadHtml(content);

            var priceNode = htmlDocument.DocumentNode.SelectSingleNode("//div[contains(@class, 'price-lg')]");

            if (priceNode == null)
            {
                return null;
            }

            var priceString = priceNode.InnerText.Replace("€", "").Trim();
            var price = decimal.Parse(priceString, CultureInfo.InvariantCulture);
            var productUrl = priceNode.SelectSingleNode("./a").GetAttributeValue("href", "");

            var storeName = htmlDocument.DocumentNode.SelectSingleNode("//div[contains(@class, 'store-name')]").InnerText.Trim();

            var priceRecord = new PriceRecord
            {
                Price = price,
                Timestamp = System.DateTime.UtcNow,
                Url = productUrl,
                Store = new Store { Name = storeName }
            };

            return priceRecord;
        }
    }
}
