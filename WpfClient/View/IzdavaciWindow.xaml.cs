using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Core.Controller;
using Core.Models;
using Core.Observer;
using WpfClient.DTO;

namespace WpfClient.View
{
    public partial class IzdavaciWindow : Window, IObserver
    {
        private readonly IzdavacController _izdavacController;
        private readonly AutorController _autorController;
        private readonly KnjigaController _knjigaController;

        public ObservableCollection<IzdavacDTO> Izdavaci { get; set; }
        public IzdavacDTO? SelectedIzdavac { get; set; }

        public IzdavaciWindow(IzdavacController izdavacController, AutorController autorController, KnjigaController knjigaController)
        {
            InitializeComponent();
            DataContext = this;

            _izdavacController = izdavacController;
            _autorController = autorController;
            _knjigaController = knjigaController;

            Izdavaci = new ObservableCollection<IzdavacDTO>();
            _izdavacController.Subscribe(this);

            Update();
        }

        public void Update()
        {
            Izdavaci.Clear();
            foreach (Izdavac izdavac in _izdavacController.GetAll())
            {
                string sefPrikaz = "Nije postavljen";
                if (izdavac.SefIzdavacaId > 0)
                {
                    Autor? sef = _autorController.GetById(izdavac.SefIzdavacaId);
                    if (sef != null)
                    {
                        sefPrikaz = $"{sef.Ime} {sef.Prezime}";
                    }
                }

                Izdavaci.Add(new IzdavacDTO(izdavac, sefPrikaz));
            }
        }

        private void Input_Changed(object sender, EventArgs e)
        {
            if (DodajButton == null) return;

            DodajButton.IsEnabled =
                !string.IsNullOrWhiteSpace(SifraTextBox.Text) &&
                !string.IsNullOrWhiteSpace(NazivTextBox.Text);
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            Izdavac noviIzdavac = new Izdavac(
                0,
                SifraTextBox.Text.Trim(),
                NazivTextBox.Text.Trim()
            );

            _izdavacController.Add(noviIzdavac);

            SifraTextBox.Clear();
            NazivTextBox.Clear();
        }

        private void Obrisi_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedIzdavac == null)
            {
                MessageBox.Show("Izaberite izdavača kog želite da obrišete.", "Brisanje izdavača",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool imaKnjige = _knjigaController.GetAll().Any(k => k.IzdavacId == SelectedIzdavac.Id);
            if (imaKnjige)
            {
                MessageBox.Show("Nije moguće obrisati izdavača jer postoje knjige povezane sa njim.", "Brisanje izdavača",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Da li ste sigurni da želite da obrišete izdavača?",
                "Brisanje izdavača",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _izdavacController.Delete(SelectedIzdavac.Id);
            }
        }

        private void Zatvori_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}