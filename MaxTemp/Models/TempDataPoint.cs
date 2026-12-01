using System;

namespace MaxTemp.Models
{
    /// <summary>
    /// Represents a temperature measurement for a specific location and date.
    /// </summary>
    public class TempDataPoint
    {
        /// <summary>
        /// Gets or sets the location where the temperature was recorded.
        /// </summary>
        public string Location { get; set; }
        
        /// <summary>
        /// Gets or sets the date of the temperature measurement.
        /// </summary>
        public DateTime Date { get; set; }
        
        /// <summary>
        /// Gets or sets the measured temperature value.
        /// </summary>
        public double Value { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="TempDataPoint"/> class.
        /// </summary>
        /// <param name="location">The location of the measurement.</param>
        /// <param name="date">The date when the temperature was recorded.</param>
        /// <param name="value">The measured temperature value.</param>

        public TempDataPoint(string location, DateTime date, double value)
        {
            Location = location;
            Date = date;
            Value = value;
        }
    }
}