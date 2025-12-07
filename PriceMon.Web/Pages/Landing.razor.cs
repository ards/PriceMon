using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PriceMon.Core.Entities;

namespace PriceMon.Web.Pages
{
    public partial class Landing
    {
        [Inject]
        private HttpClient Http { get; set; }

        private string searchQuery;
        private List<Product> searchResults;
        private TopMovers topMovers = new TopMovers();

        protected override async Task OnInitializedAsync()
        {
            topMovers = await Http.GetFromJsonAsync<TopMovers>("api/products/top-movers");
        }

        private async Task Search()
        {
            searchResults = await Http.GetFromJsonAsync<List<Product>>($"api/products/search?query={searchQuery}");
        }

        public class TopMovers
        {
            public List<Mover> Gainers { get; set; } = new List<Mover>();
            public List<Mover> Losers { get; set; } = new List<Mover>();
        }

        public class Mover
        {
            public Product Product { get; set; }
            public decimal Change { get; set; }
        }
    }
}
