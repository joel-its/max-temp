using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;
using System.Globalization;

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
            //Dialog öffnen um die Datei auszuwählen.
            var dialog = new OpenFileDialog() { Filter = "CSV-Dateien (*.csv)|*.csv|Alle Dateien (*.*)|*.*" };
            if (dialog.ShowDialog() != true) return;

            int ignoredLines = 0;
            List<TempDataPoint> tempDataPoints = new List<TempDataPoint>();

            // Datei wird automatisch wieder Freigegeben.
            using (var reader = new StreamReader(dialog.FileName))
            {
                while (!reader.EndOfStream)
                {
                    try
                    {
                        string line = reader.ReadLine();

                        if (string.IsNullOrWhiteSpace(line))
                        {
                            ignoredLines++;
                            continue;
                        }

                        string[] lineSplitted = line.Split(',');

                        var location = lineSplitted[0];
                        var date = DateTime.ParseExact(lineSplitted[1], "yyyy-MM-dd HH:mm:ss",
                            CultureInfo.InvariantCulture);
                        var value = double.Parse(lineSplitted[2].Replace(',', '.'), CultureInfo.InvariantCulture);

                        tempDataPoints.Add(new TempDataPoint(location, date, value));
                    }
                    catch
                    {
                        ignoredLines++;
                    }
                }
          
            }

            double maxValue = tempDataPoints.Max(t => t.Value);

            //Höchstwert auf Oberfläche ausgeben.
            lblAusgabe.Content =
                $"{maxValue} Grad ist die höchste Temperatur\n" +
                $"{ignoredLines} Zeilen ignoriert";

            //MessageBox.Show("Gleich kachelt das Programm...");
            //kommentieren Sie die Exception aus.
            //throw new Exception("peng");
        }
    }
}
