using System.Collections.Generic;
using System.Linq;
using MaxTemp.Models;

namespace MaxTemp.Services
{
    /// <summary>
    /// Provides methods for analyzing temperature data.
    /// </summary>
    public class TemperatureAnalyzer
    {
        /// <summary>
        /// Returns the temperature data point with the highest recorded value.
        /// </summary>
        /// <param name="dataPoints">The collection of temperature data points to analyze.</param>
        /// <returns>
        /// The temperature data point with the maximum temperature, or null if the collection is null or empty.
        /// </returns>
        public TempDataPoint GetMaximumTemperature(List<TempDataPoint> dataPoints)
        {
            if (dataPoints == null) return null;
            if (dataPoints.Count == 0) return null;

            return dataPoints.OrderByDescending(x => x.Value).First();
        }

        public TempDataPoint GetMinimumTemperature(List<TempDataPoint> dataPoints)
        {
            if (dataPoints == null) return null;
            if (dataPoints.Count == 0) return null;
            
            return dataPoints.OrderBy(x => x.Value).First();
        }

        public double GetAverageTemperature(List<TempDataPoint> dataPoints)
        {
            if (dataPoints == null || dataPoints.Count == 0) return 0;

            return dataPoints.Average(x => x.Value);
        }
    }
}