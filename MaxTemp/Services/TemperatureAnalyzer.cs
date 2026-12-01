using System.Collections.Generic;
using System.Linq;
using MaxTemp.Models;

namespace MaxTemp.Services
{
    public class TemperatureAnalyzer
    {
        public TempDataPoint GetMaximumTemperature(List<TempDataPoint> dataPoints)
        {
            if (dataPoints == null) return null;
            if (dataPoints.Count == 0) return null;

            return dataPoints.OrderByDescending(x => x.Value).First();
        }
    }
}