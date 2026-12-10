using System.Windows;
using MaxTemp.Services;
using Microsoft.Win32;

namespace MaxTemp
{
    /// <summary>
    /// Main application window.
    /// Handles user interaction and displays the analysis result.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Creates and initializes the main window.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Opens a file dialog, reads temperature data from the selected CSV file
        /// and displays the highest recorded temperature together with
        /// its location and timestamp.
        /// </summary>
        /// <param name="sender">The button that triggered the event.</param>
        /// <param name="e">Event data.</param>
        private void BtnAuswerten_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "CSV-Dateien (*.csv)|*.csv|Alle Dateien (*.*)|*.*";
            
            if (dialog.ShowDialog() != true) return;

            var reader = new TemperatureCsvReader();
            var result = reader.Read(dialog.FileName);
            var analyser = new TemperatureAnalyzer();

            var maxPoint = analyser.GetMaximumTemperature(result.DataPoints);
            var minPoint = analyser.GetMinimumTemperature(result.DataPoints);

            var averageTemperature = analyser.GetAverageTemperature(result.DataPoints).ToString("F1");

            if (result.DataPoints.Count == 0)
            {
                lblAusgabe.Text =
                    "Es konnten keine gültigen Datensätze eingelesen werden.\n" +
                    "Ignorierte Zeilen: " + result.IgnoredLines;
                return;
            }
            
            lblAusgabe.Text =
                "Höchste gemessene Temperatur\n" +
                "🌡 Temperatur: " + maxPoint.Value + " °C\n" +
                "📍 Sensor: " + maxPoint.Location + "\n" +
                "📅 Zeitpunkt: " + maxPoint.Date.ToString("dd.MM.yyyy HH:mm:ss") +
                "\n\n" +
                "Niedrigste gemessene Temperatur\n" +
                "🌡 Temperatur: " + minPoint.Value + " °C\n" +
                "📍 Sensor: " + minPoint.Location + "\n" +
                "📅 Zeitpunkt: " + minPoint.Date.ToString("dd.MM.yyyy HH:mm:ss") +
                "\n\n" +
                "Durchschnittliche Temperatur: " + averageTemperature + " °C\n" +
                "Ignorierte Zeilen: " + result.IgnoredLines;
        }
    }
}