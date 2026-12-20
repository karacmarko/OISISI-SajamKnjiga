using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using Core.Controller;
using Core.Models;

namespace WpfClient.View
{
    public partial class EditKnjiga : Window
    {
        private readonly Knjiga _knjiga;
        private readonly KnjigaController _knjigaController;
        private readonly IzdavacController _izdavacController;

        public EditKnjiga(Knjiga knjiga, KnjigaController knjigaController, IzdavacController izdavacController)
        {
            InitializeComponent();

            _knjiga = knjiga;
            _knjigaController = knjigaController;
            _izdavacController = izdavacController;

            LoadKnjigaData();
            ValidateForm();
        }

        private void LoadKnjigaData()
        {
            List<Izdavac> izdavaci = _izdavacController.GetAll();
            IzdavacComboBox.ItemsSource = izdavaci;

            IsbnTextBox.Text = _knjiga.ISBN;
            NazivTextBox.Text = _knjiga.Naziv;
            ZanrTextBox.Text = _knjiga.Zanr;
            GodinaIzdanjaTextBox.Text = _knjiga.GodinaIzdanja.ToString();
            CenaTextBox.Text = _knjiga.Cena.ToString(CultureInfo.InvariantCulture);
            BrojStranaTextBox.Text = _knjiga.BrojStrana.ToString();

            IzdavacComboBox.SelectedItem = izdavaci.Find(i => i.Id == _knjiga.IzdavacId);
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

            _knjiga.ISBN = IsbnTextBox.Text.Trim();
            _knjiga.Naziv = NazivTextBox.Text.Trim();
            _knjiga.Zanr = ZanrTextBox.Text.Trim();
            _knjiga.GodinaIzdanja = int.Parse(GodinaIzdanjaTextBox.Text.Trim());
            _knjiga.Cena = double.Parse(cenaText, NumberStyles.Any, CultureInfo.InvariantCulture);
            _knjiga.BrojStrana = int.Parse(BrojStranaTextBox.Text.Trim());
            _knjiga.IzdavacId = izdavacId;

            _knjigaController.Update(_knjiga);
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}