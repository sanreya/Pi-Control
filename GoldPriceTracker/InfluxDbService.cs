using InfluxDB.Client.Api.Domain;
using InfluxDB.Client.Writes;
using InfluxDB.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoldPriceTracker
{
    public class InfluxDbService
    {
        private readonly string _bucket = "A"; 
        private readonly string _org = "A"; 
        private readonly string _token = "AHZK7qBHw6hr4u0kbnZ9wuWDHcwXwpKCo1h6lH8YPWZnZ1WaxDZOzU1W9UZtgis6meWtjPhyHS3AVjcSNR3FCQ=="; 
        private readonly string _url = "http://localhost:8086"; 

        private readonly InfluxDBClient _influxDBClient;

        public InfluxDbService()
        {
            _influxDBClient = InfluxDBClientFactory.Create(_url, _token.ToCharArray());
        }

        public async Task WriteGoldPriceAsync(double price, DateTime timestamp)
        {
            var writeApi = _influxDBClient.GetWriteApiAsync();

            try
            {
                var point = PointData.Measurement(" ")
                                     .Field("price", price)
                                     .Timestamp(timestamp, WritePrecision.Ns);

                await writeApi.WritePointAsync(point, _bucket, _org);
            }
            finally
            {
                // Since WriteApiAsync does not implement IDisposable, we do not need to dispose of it.
                // The InfluxDBClient itself will handle resource management.
            }
        }
    }
}

