using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoldPriceTracker
{
    public class AlphaVantageClient
    {
        private static readonly string apiKey = "9M5N1DFIU84Q18WR"; 
        private static readonly string apiUrl = "https://www.alphavantage.co/query?function=TIME_SERIES_INTRADAY&symbol=GOLD&interval=1min&apikey=" + apiKey;

        public async Task<JObject> GetGoldPriceAsync()
        {
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(apiUrl);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                JObject json = JObject.Parse(responseBody);
                return json;
            }
        }
    }
}
