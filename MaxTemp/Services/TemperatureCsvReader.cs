using System;
using System.Globalization;
using System.IO;
using MaxTemp.Models;

namespace MaxTemp.Services
{
    /// <summary>
    /// Provides functionality for reading temperature data from CSV files.
    /// </summary>
    public class TemperatureCsvReader
    {
        /// <summary>
        /// Reads temperature data from the specified CSV file.
        /// </summary>
        /// <param name="fileName">The path to the CSV file.</param>
        /// <returns>
        /// A <see cref="ReadResult"/> containing the parsed temperature data points
        /// and the number of ignored lines.
        /// </returns>
        public ReadResult Read(string fileName)
        {
            var result = new ReadResult();
            using (var stream = new StreamReader(fileName))
            {
                while (!stream.EndOfStream)
                {
                    var line = stream.ReadLine();
                    ProcessLine(line, result);
                }
            }

            return result;
        }

        /// <summary>
        /// Processes a single CSV line and adds a valid data point to the result.
        /// Invalid lines are counted as ignored.
        /// </summary>
        /// <param name="line">The CSV line to process.</param>
        /// <param name="result">The result object to update.</param>
        private void ProcessLine(string line, ReadResult result)
        {
            TempDataPoint dataPoint;

            if (!TryParseDataPoint(line, out dataPoint))
            {
                result.IgnoredLines++;
                return;
            }
            
            result.DataPoints.Add(dataPoint);
        }

        /// <summary>
        /// Attempts to parse a CSV line into a temperature data point.
        /// </summary>
        /// <param name="line">The CSV line to parse.</param>
        /// <param name="dataPoint">
        /// When this method returns, contains the parsed temperature data point if successful;
        /// otherwise, null.
        /// </param>
        /// <returns>True if the line could be parsed successfully; otherwise, false.</returns>

        private bool TryParseDataPoint(string line, out TempDataPoint dataPoint)
        {
            dataPoint = null;

            if (string.IsNullOrEmpty(line)) return false;

            string[] parts = line.Split(',');

            if (parts.Length != 3 && parts.Length != 4) return false;

            string location = parts[0];

            DateTime date;
            if (!TryParseDate(parts[1], out date)) return false;

            string temperatureString = parts.Length == 4
                ? parts[2] + "." + parts[3]
                : parts[2];

            double value;
            if (!TryParseTemperature(temperatureString, out value)) return false;

            dataPoint = new TempDataPoint(
                location,
                date,
                value);

            return true;
        }
        /// <summary>
        /// Attempts to parse a date value using the expected CSV date format.
        /// </summary>
        /// <param name="value">The date string to parse.</param>
        /// <param name="date">
        /// When this method returns, contains the parsed date if successful.
        /// </param>
        /// <returns>True if the date was parsed successfully; otherwise, false.</returns>
        private bool TryParseDate(string value, out DateTime date)
        {
            return DateTime.TryParseExact(
                value,
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date
            );
        }

        /// <summary>
        /// Attempts to parse a temperature value using invariant culture.
        /// </summary>
        /// <param name="value">The temperature string to parse.</param>
        /// <param name="temperature">
        /// When this method returns, contains the parsed temperature if successful.
        /// </param>
        /// <returns>True if the temperature was parsed successfully; otherwise, false.</returns>
        private bool TryParseTemperature(string value, out double temperature)
        {
            return double.TryParse(
                value.Replace(',', '.'),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out temperature);
        }
    }
}