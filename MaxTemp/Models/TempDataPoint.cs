using System;

namespace MaxTemp.Models
{
    public class TempDataPoint
    {
        public string Location { get; set; }
        public DateTime Date { get; set; }
        public double Value { get; set; }

        public TempDataPoint(string location, DateTime date, double value)
        {
            Location = location;
            Date = date;
            Value = value;
        }
    }
}