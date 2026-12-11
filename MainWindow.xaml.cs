using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Encodings.Web;
using System.Windows;

namespace Konyvek
{
    public partial class MainWindow : Window
    {

        ObservableCollection<könyv> könyvek = new ObservableCollection<könyv>();
        string fajl = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "konyvek.json");
        public MainWindow()
        {
            InitializeComponent();
            Load();
            BooksDataGrid.ItemsSource = könyvek;
        }
        private void Load()
        {
            try
            {
                if (!File.Exists(fajl))
                {
                    File.WriteAllText(fajl, "[]");
                }
                string json = File.ReadAllText(fajl);
                var betoltott = JsonSerializer.Deserialize<ObservableCollection<könyv>>(json);
                könyvek = betoltott ?? new ObservableCollection<könyv>();
                BooksDataGrid.ItemsSource = könyvek;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Hiba történt a betöltéskor: " + ex.Message
                );
            }
        }
        private bool Save()
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                string json = JsonSerializer.Serialize(könyvek, options);
                File.WriteAllText(fajl, json);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a mentéskor: " + ex.Message);
                return false;
            }
        }
    }
}
