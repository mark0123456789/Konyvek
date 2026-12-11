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
        private bool TryGetBook(out könyv ujKonyv)
        {
            ujKonyv = null;

            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Add meg a könyv címét!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(AuthorTextBox.Text))
            {
                MessageBox.Show("Add meg a szerzőt!");
                return false;
            }

            if (!int.TryParse(PagesTextBox.Text, out int oldalszam)
                || oldalszam <= 0)
            {
                MessageBox.Show("Az oldalszám nem megfelelő!");
                return false;
            }

            if (!int.TryParse(YearTextBox.Text, out int ev)
                || ev <= 0)
            {
                MessageBox.Show("A kiadás éve nem megfelelő!");
                return false;
            }

            if (!int.TryParse(PriceTextBox.Text, out int ar)
                || ar < 0)
            {
                MessageBox.Show("Az ár nem megfelelő!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(PublisherTextBox.Text))
            {
                MessageBox.Show("Add meg a kiadó nevét!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(CountryTextBox.Text))
            {
                MessageBox.Show("Add meg a kiadó országát!");
                return false;
            }


            var szerzok = AuthorTextBox.Text
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => x.Length > 0)
                .ToList();


            var kategoriak = CategoryTextBox.Text
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => x.Length > 0)
                .ToList();


            kiado ujKiado = new kiado(
                PublisherTextBox.Text.Trim(),
                ev,
                CountryTextBox.Text.Trim()
            );


            ujKonyv = new könyv(
                TitleTextBox.Text.Trim(),
                szerzok,
                oldalszam,
                kategoriak,
                ujKiado,
                ar,
                CompletedCheckBox.IsChecked == true
            );

            return true;
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (!TryGetBook(out könyv ujKonyv))
                return;

            könyvek.Add(ujKonyv);

            Save();

            BooksDataGrid.SelectedItem = ujKonyv;

            MessageBox.Show("A könyv sikeresen hozzáadva!");
        }
        private void BooksDataGrid_SelectionChanged(
            object sender,
            System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem is könyv k)
            {
                TitleTextBox.Text = k.cim;

                AuthorTextBox.Text = string.Join(", ", k.szerzok);

                PagesTextBox.Text = k.oldalszam.ToString();

                CategoryTextBox.Text = string.Join(", ", k.kategoriak);

                PublisherTextBox.Text = k.kiado.nev;

                YearTextBox.Text = k.kiado.kiadas_ev.ToString();

                CountryTextBox.Text = k.kiado.orszag;

                PriceTextBox.Text = k.ar.ToString();

                CompletedCheckBox.IsChecked = k.elkeszult;
            }
        }
        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            var k = BooksDataGrid.SelectedItem as könyv;
            if (k == null)
            {
                MessageBox.Show("Először válassz ki egy könyvet!");
                return;
            }

            if (!TryGetBook(out könyv ujKonyv))
                return;

            k.cim = ujKonyv.cim;
            k.szerzok = ujKonyv.szerzok;
            k.oldalszam = ujKonyv.oldalszam;
            k.kategoriak = ujKonyv.kategoriak;
            k.kiado = ujKonyv.kiado;
            k.ar = ujKonyv.ar;
            k.elkeszult = ujKonyv.elkeszult;

            BooksDataGrid.Items.Refresh();

            Save();

            MessageBox.Show("A könyv sikeresen módosítva!");
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var k = BooksDataGrid.SelectedItem as könyv;
            if (k == null)
            {
                MessageBox.Show("Először válassz ki egy könyvet!");
                return;
            }

            MessageBoxResult eredmeny = MessageBox.Show(
                "Biztosan törölni szeretnéd ezt a könyvet?",
                "Törlés megerősítése",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (eredmeny == MessageBoxResult.Yes)
            {
                könyvek.Remove(k);

                Save();

                ClearFields();

                MessageBox.Show("A könyv sikeresen törölve!");
            }
        }
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            BooksDataGrid.SelectedItem = null;
            ClearFields();
        }

        private void ClearFields()
        {
            TitleTextBox.Clear();
            AuthorTextBox.Clear();
            PagesTextBox.Clear();
            CategoryTextBox.Clear();
            PublisherTextBox.Clear();
            YearTextBox.Clear();
            CountryTextBox.Clear();
            PriceTextBox.Clear();

            CompletedCheckBox.IsChecked = false;
        }
    }
}