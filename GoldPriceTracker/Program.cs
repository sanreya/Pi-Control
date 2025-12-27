using System;
using System.Threading;
using System.Threading.Tasks;

namespace GoldPriceTracker
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var tracker = new GoldPriceTrack();
            var timer = new Timer(async _ => await tracker.TrackGoldPriceAsync(), null, 0, 60000); // Every 1 minute

            Console.WriteLine("Tracking real-time gold prices. Press any key to exit...");
            Console.ReadKey();
        }
    }
}
