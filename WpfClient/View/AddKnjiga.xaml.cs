using System;
using System.Globalization;
using System.Windows;
using Core.Controller;
using Core.Models;

namespace WpfClient.View
{
    public partial class AddKnjiga : Window
    {
        private readonly KnjigaController _knjigaController;
        private readonly IzdavacController _izdavacController;

        public AddKnjiga(KnjigaController knjigaController, IzdavacController izdavacController)
        {
            InitializeComponent();

            _knjigaController = knjigaController;
            _izdavacController = izdavacController;

            IzdavacComboBox.ItemsSource = _izdavacController.GetAll();

            ValidateForm();
        }

        private void Input_Changed(object sender, EventArgs e)
        {
            ValidateForm();
        }

        private void ValidateForm()
        {
            if (PotvrdiButton == null) return;

            bool validGodina = int.TryParse(GodinaIzdanjaTextBox.Text.Trim(), out int godina)
                && godina > 0 && godina <= DateTime.Today.Year;

            string cenaText = CenaTextBox.Text.Trim().Replace(',', '.');
            bool validCena = double.TryParse(cenaText, NumberStyles.Any, CultureInfo.InvariantCulture, out double cena)
                && cena > 0;

            bool validStrane = int.TryParse(BrojStranaTextBox.Text.Trim(), out int brojStrana)
                && brojStrana > 0;

            bool validIzdavac = IzdavacComboBox.SelectedItem != null
                || !string.IsNullOrWhiteSpace(IzdavacComboBox.Text);

            bool isValid =
                !string.IsNullOrWhiteSpace(IsbnTextBox.Text) &&
                !string.IsNullOrWhiteSpace(NazivTextBox.Text) &&
                !string.IsNullOrWhiteSpace(ZanrTextBox.Text) &&
                validGodina &&
                validCena &&
                validStrane &&
                validIzdavac;

            PotvrdiButton.IsEnabled = isValid;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            int izdavacId;
            if (IzdavacComboBox.SelectedItem is Izdavac izabraniIzdavac)
            {
                izdavacId = izabraniIzdavac.Id;
            }
            else
            {
                string nazivIzdavaca = IzdavacComboBox.Text.Trim();
                Izdavac? postojeci = _izdavacController.GetAll()
                    .Find(i => i.Naziv.Equals(nazivIzdavaca, StringComparison.OrdinalIgnoreCase));

                if (postojeci != null)
                {
                    izdavacId = postojeci.Id;
                }
                else
                {
                    string sifra = $"IZD-{_izdavacController.GetAll().Count + 1}";
                    Izdavac noviIzdavac = _izdavacController.Add(new Izdavac(0, sifra, nazivIzdavaca));
                    izdavacId = noviIzdavac.Id;
                }
            }

            string cenaText = CenaTextBox.Text.Trim().Replace(',', '.');
            double cena = double.Parse(cenaText, NumberStyles.Any, CultureInfo.InvariantCulture);

            Knjiga novaKnjiga = new Knjiga(
                0,
                IsbnTextBox.Text.Trim(),
                NazivTextBox.Text.Trim(),
                ZanrTextBox.Text.Trim(),
                int.Parse(GodinaIzdanjaTextBox.Text.Trim()),
                cena,
                int.Parse(BrojStranaTextBox.Text.Trim()),
                izdavacId
            );

            _knjigaController.Add(novaKnjiga);
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}