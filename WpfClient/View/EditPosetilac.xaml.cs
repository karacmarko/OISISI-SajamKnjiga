using System;
using System.Collections.Generic;
using System.Windows;
using Core.Controller;
using Core.Models;

namespace WpfClient.View
{
    public partial class EditPosetilac : Window
    {
        private readonly Posetilac _posetilac;
        private readonly PosetilacController _posetilacController;
        private readonly AdresaController _adresaController;

        public EditPosetilac(Posetilac posetilac, PosetilacController posetilacController, AdresaController adresaController)
        {
            InitializeComponent();

            _posetilac = posetilac;
            _posetilacController = posetilacController;
            _adresaController = adresaController;

            StatusComboBox.ItemsSource = Enum.GetValues(typeof(StatusPosetioca));

            LoadPosetilacData();
            ValidateForm();
        }

        private void LoadPosetilacData()
        {
            BrojClanskeKarteTextBox.Text = _posetilac.BrojClanskeKarte;
            ImeTextBox.Text = _posetilac.Ime;
            PrezimeTextBox.Text = _posetilac.Prezime;
            DatumRodjenjaPicker.SelectedDate = _posetilac.DatumRodjenja;
            TelefonTextBox.Text = _posetilac.KontaktTelefon;
            EmailTextBox.Text = _posetilac.Email;
            StatusComboBox.SelectedItem = _posetilac.Status;

            Adresa? adresa = _adresaController.GetById(_posetilac.AdresaId);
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

            bool isValid =
                !string.IsNullOrWhiteSpace(BrojClanskeKarteTextBox.Text) &&
                !string.IsNullOrWhiteSpace(ImeTextBox.Text) &&
                !string.IsNullOrWhiteSpace(PrezimeTextBox.Text) &&
                DatumRodjenjaPicker.SelectedDate.HasValue &&
                DatumRodjenjaPicker.SelectedDate.Value <= DateTime.Today &&
                !string.IsNullOrWhiteSpace(TelefonTextBox.Text) &&
                !string.IsNullOrWhiteSpace(EmailTextBox.Text) &&
                EmailTextBox.Text.Contains("@") &&
                EmailTextBox.Text.Contains(".") &&
                StatusComboBox.SelectedItem != null &&
                !string.IsNullOrWhiteSpace(AdresaTextBox.Text);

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
            Adresa? postojecaAdresa = _adresaController.GetById(_posetilac.AdresaId);
            if (postojecaAdresa != null)
            {
                Adresa izmenjenaAdresa = ParseAdresa(AdresaTextBox.Text, postojecaAdresa.Id);
                _adresaController.Update(izmenjenaAdresa);
            }
            else
            {
                Adresa novaAdresa = _adresaController.Add(ParseAdresa(AdresaTextBox.Text, 0));
                _posetilac.AdresaId = novaAdresa.Id;
            }

            _posetilac.BrojClanskeKarte = BrojClanskeKarteTextBox.Text.Trim();
            _posetilac.Ime = ImeTextBox.Text.Trim();
            _posetilac.Prezime = PrezimeTextBox.Text.Trim();
            _posetilac.DatumRodjenja = DatumRodjenjaPicker.SelectedDate!.Value;
            _posetilac.KontaktTelefon = TelefonTextBox.Text.Trim();
            _posetilac.Email = EmailTextBox.Text.Trim();
            _posetilac.Status = (StatusPosetioca)StatusComboBox.SelectedItem;

            _posetilacController.Update(_posetilac);
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}