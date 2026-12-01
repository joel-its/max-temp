using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using MaxTemp.Services;
using Microsoft.Win32;

namespace MaxTemp
{
    /// <summary>
    /// Interaktionslogik für MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Diese Routine (EventHandler des Buttons Auswerten) liest die Werte
        /// zeilenweise aus der Datei temps.csv aus, merkt sich den höchsten Wert
        /// und gibt diesen auf der Oberfläche aus.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnAuswerten_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "CSV-Dateien (*.csv)|*.csv|Alle Dateien (*.*)|*.*";
            
            if (dialog.ShowDialog() != true) return;

            var reader = new TemperatureCsvReader();
            var result = reader.Read(dialog.FileName);
            var analyser = new TemperatureAnalyzer();

            var maxPoint = analyser.GetMaximumTemperature(result.DataPoints);

            if (result.DataPoints.Count == 0)
            {
                lblAusgabe.Text =
                    "Es konnten keine gültigen Datensätze eingelesen werden.\n" +
                    "Ignorierte Zeilen: " + result.IgnoredLines;
                return;
            }
            
            lblAusgabe.Text =
                "Höchste gemessene Temperatur\n\n" +
                "🌡 Temperatur: " + maxPoint.Value + " °C\n" +
                "📍 Ort: " + maxPoint.Location + "\n" +
                "📅 Zeitpunkt: " + maxPoint.Date.ToString("dd.MM.yyyy HH:mm:ss") + "\n\n" +
                "Ignorierte Zeilen: " + result.IgnoredLines;
        }
    }
}