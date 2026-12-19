using System;
using System.Windows;
using Core.Controller;
using Core.Models;

namespace WpfClient.View
{
    public partial class AddPosetilac : Window
    {
        private readonly PosetilacController _posetilacController;
        private readonly AdresaController _adresaController;

        public AddPosetilac(PosetilacController posetilacController, AdresaController adresaController)
        {
            InitializeComponent();

            _posetilacController = posetilacController;
            _adresaController = adresaController;

            StatusComboBox.ItemsSource = Enum.GetValues(typeof(StatusPosetioca));
            StatusComboBox.SelectedIndex = 0;

            ValidateForm();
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

            Posetilac noviPosetilac = new Posetilac(
                0,
                ImeTextBox.Text.Trim(),
                PrezimeTextBox.Text.Trim(),
                DatumRodjenjaPicker.SelectedDate!.Value,
                novaAdresa.Id,
                TelefonTextBox.Text.Trim(),
                EmailTextBox.Text.Trim(),
                BrojClanskeKarteTextBox.Text.Trim(),
                1,
                (StatusPosetioca)StatusComboBox.SelectedItem
            );

            _posetilacController.Add(noviPosetilac);
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}