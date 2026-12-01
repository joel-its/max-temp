using System.Collections.Generic;
using System.Linq;
using MaxTemp.Models;

namespace MaxTemp.Services
{
    public class TemperatureAnalyzer
    {
        public double GetMaximumTemperature(List<TempDataPoint> dataPoints)
        {
            if (dataPoints == null) return 0;
            if (dataPoints.Count == 0) return 0;

            return dataPoints.Max(x => x.Value);
        }
    }
}