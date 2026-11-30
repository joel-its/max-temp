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

            List<TempDataPoint> tempDataPoints = new List<TempDataPoint>();

            // Datei wird automatisch wieder Freigegeben.
            using (var reader = new StreamReader(dialog.FileName))
            {

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLineAsync().Result;
                    string[] lineSplitted = line.Split(',');

                    var location = lineSplitted[0];
                    var date = DateTime.Parse(lineSplitted[1]);
                    var value = lineSplitted[2];

                    tempDataPoints.Add(new TempDataPoint(location, date, value));
                }
          
            }

            //Anfangswert setzen, um sinnvoll vergleichen zu können.
            double maxValue = double.MinValue;


            //In einer Schleife die Werte holen und auswerten. Den größten Wert "merken".
            foreach (TempDataPoint temp in tempDataPoints)
            {
                if (double.Parse(temp.Value, CultureInfo.InvariantCulture) > maxValue)
                {
                    maxValue = double.Parse(temp.Value, CultureInfo.InvariantCulture);
                }
            }

            //Höchstwert auf Oberfläche ausgeben.
            lblAusgabe.Content = maxValue + " Grad ist die höchste Temperatur";

            //MessageBox.Show("Gleich kachelt das Programm...");
            //kommentieren Sie die Exception aus.
            //throw new Exception("peng");
        }
    }
}
