using System.Collections.Generic;

namespace MaxTemp.Models
{
    public class ReadResult
    {
        public List<TempDataPoint> DataPoints { get; set; }
        public int IgnoredLines {  get; set; }

        public ReadResult()
        {
            DataPoints = new List<TempDataPoint>();
        }
    }
}