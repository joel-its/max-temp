using System.Collections.Generic;

namespace MaxTemp.Models
{
    /// <summary>
    /// Stores the result of a CSV import operation.
    /// Contains all successfully loaded temperature records
    /// and the number of ignored lines.
    /// </summary>
    public class ReadResult
    {
        /// <summary>
        /// Collection of valid temperature records.
        /// </summary>
        public List<TempDataPoint> DataPoints { get; set; }
        
        /// <summary>
        /// Number of lines that could not be processed.
        /// </summary>
        public int IgnoredLines {  get; set; }
        
        /// <summary>
        /// Creates a new result object with an empty list of data points.
        /// </summary>
        public ReadResult()
        {
            DataPoints = new List<TempDataPoint>();
        }
    }
}