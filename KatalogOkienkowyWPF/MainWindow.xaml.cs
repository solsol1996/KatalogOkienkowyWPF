using System.Security.Authentication.ExtendedProtection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KatalogOkienkowyWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Produkt> produkty;
        public MainWindow()
        {
            InitializeComponent();

            //stwórz listę kilku produktów - części komputerowych
            //zamiast List<Produkt> produkty = new List<Produkt>
            //używamy pola klasy MainWindow, żeby można było z tej listy korzystać w
            //innych metodach klasy MainWindow
            produkty = new List<Produkt>
            {
                new Produkt("Procesor Intel Core i9", 1500.00, "Procesory", 10),
                new Produkt("Karta graficzna NVIDIA GeForce RTX 3080", 4000.00, "Karty graficzne", 5),
                new Produkt("Płyta główna ASUS ROG Strix Z590-E", 1200.00, "Płyty główne", 8),
                new Produkt("Pamięć RAM Corsair Vengeance LPX 16GB", 400.00, "Pamięci RAM", 20),
                new Produkt("Dysk SSD Samsung 970 EVO Plus 1TB", 600.00, "Dyski SSD", 15)
            };

            //EtykietaLiczbaProduktow.Text = produkty.Count.ToString();
            //EtykietaWartoscMagazynu.Text = $"{Produkt.ObliczWartoscMagazynu(produkty):f2} zł";
            //przeniesione do AktualizujStatystyki() żeby można było z niej korzystać w
            //innych metodach klasy MainWindow
            AktualizujStatystyki();
            PrzyciskDodaj.IsEnabled = false; // przycisk dodawania produktu jest nieaktywny na początku
        }
        private void AktualizujStatystyki()
        {
            EtykietaLiczbaProduktow.Text = produkty.Count.ToString();
            EtykietaWartoscMagazynu.Text = $"{Produkt.ObliczWartoscMagazynu(produkty):f2} zł";
        }
        private void ZamknijOkno(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            if (produkty.Count == 0)
            {
                MessageBox.Show(
                    "Brak produktów do usunięcia.",
                    "Informacja",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            // ZAD2. Wyświetl nazwę produktu w oknie modalnym z zapytaniem, czy na pewno usunąć produkt
            int ostatniIndeks = produkty.Count - 1;
            var produktDoUsuniecia = produkty[ostatniIndeks];
            string nazwaProduktu = produktDoUsuniecia.Nazwa; // dopasuj nazwę właściwości, np. .Name lub .ToString()

            MessageBoxResult potwierdzenie = MessageBox.Show(
                $"Czy na pewno usunąć produkt: \"{nazwaProduktu}\"?",
                "Potwierdzenie usunięcia",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (potwierdzenie == MessageBoxResult.Yes)
            {
                produkty.RemoveAt(ostatniIndeks); // Usuwa ostatni produkt z listy
                AktualizujStatystyki();            // Aktualizuje statystyki po usunięciu produktu
            }
        }

        private void ZamykanieOkna(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // to tylko wyświetli okienko ale nie zrobi nic z informacją zwrotną
            //MessageBox.Show("Zamknąć katalog?", "Zamykanie", MessageBoxButton.YesNo, MessageBoxImage.Question);
            //to samo ale odbieramy wynik
            MessageBoxResult result = MessageBox.Show("Zamknąć katalog?",
                                                    "Zamykanie",
                                                    MessageBoxButton.YesNo,
                                                    MessageBoxImage.Question);
            //jeśli kliknięto "Nie" to anulujemy zamykanie okna
            if (result == MessageBoxResult.No)
            {
                e.Cancel = true; //zdarzenie zamykania okna zostaje anulowane
            }
        }

        private void NowyProduktZmianaKategorii(object sender, RoutedEventArgs e)
        {
            if (ComboBoxKategoriaProduktu.SelectedItem is ComboBoxItem selectedItem)
            {
                string wybranaKategoria = selectedItem.Content.ToString() ?? string.Empty;
                // Tutaj możesz dodać logikę, co zrobić po zmianie kategorii
                EtykietaPodglad.Text = $"Wybrano kategorię: {wybranaKategoria}";
            }
        }

        private void ZmianaDostempnosci(object sender, RoutedEventArgs e)
        {
            if (CheckBoxDostepnoscProduktu.IsChecked == true)
            {
                EtykietaPodglad.Text = "Produkt dostępny";
            }
            else
            {
                EtykietaPodglad.Text = "Produkt niedostępny";
            }
        }

        private void ZmianaTekstu(object sender, TextChangedEventArgs e)
        {
            TextBox pole = (TextBox)sender;

            if (pole == TextBoxCenaProduktu || pole == TextBoxIloscProduktu)
            {
                bool poprawneDane = !string.IsNullOrEmpty(pole.Text);
                pole.Background = poprawneDane ? Brushes.White : Brushes.MistyRose;
                PrzyciskDodaj.IsEnabled = poprawneDane;
                if (pole.Text == "")
                {
                    poprawneDane = false;
                }
                if (double.TryParse(pole.Text, out double wynik))
                {
                    if (wynik < 0)
                    {
                        poprawneDane = false;
                    }
                }
                else
                {
                    poprawneDane = false;
                }
                pole.Background = poprawneDane ? Brushes.White : Brushes.MistyRose;
                
            }
            if(TextBoxNazwaProduktu.Background == Brushes.White && 
                TextBoxCenaProduktu.Background == Brushes.White && 
                TextBoxIloscProduktu.Background == Brushes.White)
            {
                PrzyciskDodaj.IsEnabled = true;
            }
            else
            {
                PrzyciskDodaj.IsEnabled = false;
            }
            GenerujPoglad();
        }

        public void GenerujPoglad()
        {
            string pogladProduktu = string.Empty;
            pogladProduktu += $"Nazwa: {TextBoxNazwaProduktu.Text}\n";
            pogladProduktu += $"Cena: {TextBoxCenaProduktu.Text}\n";
            pogladProduktu += $"Kategoria: {(ComboBoxKategoriaProduktu.SelectedItem as ComboBoxItem)?.Content}\n";
            pogladProduktu += $"Dostępność: {(CheckBoxDostepnoscProduktu.IsChecked == true ? "Dostępny" : "Niedostępny")}\n";
            pogladProduktu += $"Ilość: {TextBoxIloscProduktu.Text}\n";
            EtykietaPodglad.Text = pogladProduktu;
        }
    }
}