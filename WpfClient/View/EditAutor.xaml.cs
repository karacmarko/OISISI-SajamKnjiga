using System;
using System.Collections.Generic;
using System.Windows;
using Core.Controller;
using Core.Models;

namespace WpfClient.View
{
    public partial class EditAutor : Window
    {
        private readonly Autor _autor;
        private readonly AutorController _autorController;
        private readonly AdresaController _adresaController;

        public EditAutor(Autor autor, AutorController autorController, AdresaController adresaController)
        {
            InitializeComponent();

            _autor = autor;
            _autorController = autorController;
            _adresaController = adresaController;

            LoadAutorData();
            ValidateForm();
        }

        private void LoadAutorData()
        {
            ImeTextBox.Text = _autor.Ime;
            PrezimeTextBox.Text = _autor.Prezime;
            DatumRodjenjaPicker.SelectedDate = _autor.DatumRodjenja;
            TelefonTextBox.Text = _autor.Telefon;
            EmailTextBox.Text = _autor.Email;
            BrojLicneKarteTextBox.Text = _autor.BrojLicneKarte;
            GodineIskustvaTextBox.Text = _autor.GodineIskustva.ToString();

            Adresa? adresa = _adresaController.GetById(_autor.AdresaId);
            AdresaTextBox.Text = FormatAdresaForEdit(adresa);
        }

        private string FormatAdresaForEdit(Adresa? adresa)
        {
            if (adresa == null) return string.Empty;

            var parts = new List<string>();
            string ulicaIBroj = $"{adresa.Ulica} {adresa.Broj}".Trim();
            if (!string.IsNullOrWhiteSpace(ulicaIBroj)) parts.Add(ulicaIBroj);
            if (!string.IsNullOrWhiteSpace(adresa.Grad)) parts.Add(adresa.Grad);
            if (!string.IsNullOrWhiteSpace(adresa.Drzava)) parts.Add(adresa.Drzava);

            return string.Join(", ", parts);
        }

        private void Input_Changed(object sender, EventArgs e)
        {
            ValidateForm();
        }

        private void ValidateForm()
        {
            if (PotvrdiButton == null) return;

            bool validGodine = int.TryParse(GodineIskustvaTextBox.Text.Trim(), out int godine) && godine >= 0;

            bool isValid =
                !string.IsNullOrWhiteSpace(ImeTextBox.Text) &&
                !string.IsNullOrWhiteSpace(PrezimeTextBox.Text) &&
                DatumRodjenjaPicker.SelectedDate.HasValue &&
                DatumRodjenjaPicker.SelectedDate.Value <= DateTime.Today &&
                !string.IsNullOrWhiteSpace(AdresaTextBox.Text) &&
                !string.IsNullOrWhiteSpace(TelefonTextBox.Text) &&
                !string.IsNullOrWhiteSpace(EmailTextBox.Text) &&
                EmailTextBox.Text.Contains("@") &&
                EmailTextBox.Text.Contains(".") &&
                !string.IsNullOrWhiteSpace(BrojLicneKarteTextBox.Text) &&
                validGodine;

            PotvrdiButton.IsEnabled = isValid;
        }

        private Adresa ParseAdresa(string input, int existingId)
        {
            string[] parts = input.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length >= 4)
            {
                return new Adresa(existingId, parts[0], parts[1], parts[2], parts[3]);
            }

            if (parts.Length >= 2)
            {
                string ulicaIBroj = parts[0];
                string ulica = ulicaIBroj;
                string broj = string.Empty;

                int lastSpace = ulicaIBroj.LastIndexOf(' ');
                if (lastSpace > 0)
                {
                    ulica = ulicaIBroj.Substring(0, lastSpace).Trim();
                    broj = ulicaIBroj.Substring(lastSpace + 1).Trim();
                }

                string grad = parts[1];
                string drzava = parts.Length >= 3 ? parts[2] : "Srbija";

                return new Adresa(existingId, ulica, broj, grad, drzava);
            }

            return new Adresa(existingId, input.Trim(), string.Empty, string.Empty, "Srbija");
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            Adresa? postojecaAdresa = _adresaController.GetById(_autor.AdresaId);
            if (postojecaAdresa != null)
            {
                Adresa izmenjenaAdresa = ParseAdresa(AdresaTextBox.Text, postojecaAdresa.Id);
                _adresaController.Update(izmenjenaAdresa);
            }
            else
            {
                Adresa novaAdresa = _adresaController.Add(ParseAdresa(AdresaTextBox.Text, 0));
                _autor.AdresaId = novaAdresa.Id;
            }

            _autor.Ime = ImeTextBox.Text.Trim();
            _autor.Prezime = PrezimeTextBox.Text.Trim();
            _autor.DatumRodjenja = DatumRodjenjaPicker.SelectedDate!.Value;
            _autor.Telefon = TelefonTextBox.Text.Trim();
            _autor.Email = EmailTextBox.Text.Trim();
            _autor.BrojLicneKarte = BrojLicneKarteTextBox.Text.Trim();
            _autor.GodineIskustva = int.Parse(GodineIskustvaTextBox.Text.Trim());

            _autorController.Update(_autor);
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}