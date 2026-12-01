using System;
using System.Globalization;
using System.IO;
using MaxTemp.Models;

namespace MaxTemp.Services
{
    public class TemperatureCsvReader
    {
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

        private bool TryParseDataPoint(string line, out TempDataPoint dataPoint)
        {
            dataPoint = null;
            
            if (string.IsNullOrEmpty(line)) return false;
            string[] parts = line.Split(',');
            
            if (parts.Length != 3) return false;
            string location = parts[0];

            DateTime date;
            if (!TryParseDate(parts[1], out date)) return false;
            
            double value;
            if (!TryParseTemperature(parts[2], out value)) return false;
            
            dataPoint = new TempDataPoint(
                location,
                date,
                value);

            return true;
        }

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