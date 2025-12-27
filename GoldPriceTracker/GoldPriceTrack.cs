using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoldPriceTracker
{
    public class GoldPriceTrack
    {
        private readonly AlphaVantageClient _alphaVantageClient;
        private readonly InfluxDbService _influxDbService;

        public GoldPriceTrack()
        {
            _alphaVantageClient = new AlphaVantageClient();
            _influxDbService = new InfluxDbService();
        }

        public async Task TrackGoldPriceAsync()
        {
            JObject goldPriceJson = await _alphaVantageClient.GetGoldPriceAsync();
            double latestGoldPrice = GoldPriceParser.ParseLatestGoldPrice(goldPriceJson);

            DateTime timestamp = DateTime.UtcNow;
            await _influxDbService.WriteGoldPriceAsync(latestGoldPrice, timestamp);

            Console.WriteLine($"Stored Gold Price: {latestGoldPrice} at {timestamp}");
        }
    }
}
