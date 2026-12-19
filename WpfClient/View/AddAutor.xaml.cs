using System;
using System.Windows;
using Core.Controller;
using Core.Models;

namespace WpfClient.View
{
    public partial class AddAutor : Window
    {
        private readonly AutorController _autorController;
        private readonly AdresaController _adresaController;

        public AddAutor(AutorController autorController, AdresaController adresaController)
        {
            InitializeComponent();

            _autorController = autorController;
            _adresaController = adresaController;

            ValidateForm();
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

        private Adresa ParseAdresa(string input)
        {
            string[] parts = input.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length >= 4)
            {
                return new Adresa(0, parts[0], parts[1], parts[2], parts[3]);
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

                return new Adresa(0, ulica, broj, grad, drzava);
            }

            return new Adresa(0, input.Trim(), string.Empty, string.Empty, "Srbija");
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            Adresa novaAdresa = _adresaController.Add(ParseAdresa(AdresaTextBox.Text));

            Autor noviAutor = new Autor(
                0,
                ImeTextBox.Text.Trim(),
                PrezimeTextBox.Text.Trim(),
                DatumRodjenjaPicker.SelectedDate!.Value,
                novaAdresa.Id,
                TelefonTextBox.Text.Trim(),
                EmailTextBox.Text.Trim(),
                BrojLicneKarteTextBox.Text.Trim(),
                int.Parse(GodineIskustvaTextBox.Text.Trim())
            );

            _autorController.Add(noviAutor);
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}