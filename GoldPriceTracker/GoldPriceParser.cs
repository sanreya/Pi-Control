using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoldPriceTracker
{
    public class GoldPriceParser
    {
        public static double ParseLatestGoldPrice(JObject json)
        {
            var timeSeries = json["Time Series (1min)"];
            var latestEntry = timeSeries.First;
            var price = latestEntry.First["4. close"].Value<double>();
            return price;
        }
    }
}
