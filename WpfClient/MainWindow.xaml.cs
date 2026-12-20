using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Core.Controller;
using Core.Models;
using Core.Observer;
using WpfClient.DTO;
using WpfClient.View;

namespace WpfClient
{
    public partial class MainWindow : Window, IObserver
    {
        private readonly AdresaController _adresaController;
        private readonly PosetilacController _posetilacController;
        private readonly AutorController _autorController;
        private readonly KnjigaController _knjigaController;
        private readonly IzdavacController _izdavacController;
        private readonly KupovinaController _kupovinaController;
        private readonly DispatcherTimer _clockTimer;

        public ObservableCollection<PosetilacDTO> Posetioci { get; set; }
        public ObservableCollection<AutorDTO> Autori { get; set; }
        public ObservableCollection<KnjigaDTO> Knjige { get; set; }

        public PosetilacDTO? SelectedPosetilac { get; set; }
        public AutorDTO? SelectedAutor { get; set; }
        public KnjigaDTO? SelectedKnjiga { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            _adresaController = new AdresaController();
            _posetilacController = new PosetilacController();
            _autorController = new AutorController();
            _knjigaController = new KnjigaController();
            _izdavacController = new IzdavacController();
            _kupovinaController = new KupovinaController();

            _adresaController.Subscribe(this);
            _posetilacController.Subscribe(this);
            _autorController.Subscribe(this);
            _knjigaController.Subscribe(this);

            Posetioci = new ObservableCollection<PosetilacDTO>();
            Autori = new ObservableCollection<AutorDTO>();
            Knjige = new ObservableCollection<KnjigaDTO>();

            Update();

            _clockTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _clockTimer.Tick += (s, e) => UpdateDateTime();
            _clockTimer.Start();
            UpdateDateTime();
        }

        public void Update()
        {
            Posetioci.Clear();
            foreach (Posetilac p in _posetilacController.GetAll())
            {
                Posetioci.Add(new PosetilacDTO(p, FormatAdresa(p.AdresaId)));
            }

            Autori.Clear();
            foreach (Autor a in _autorController.GetAll())
            {
                Autori.Add(new AutorDTO(a, FormatAdresa(a.AdresaId)));
            }

            Knjige.Clear();
            foreach (Knjiga k in _knjigaController.GetAll())
            {
                Knjige.Add(new KnjigaDTO(k));
            }
        }

        private string FormatAdresa(int adresaId)
        {
            Adresa? adresa = _adresaController.GetById(adresaId);
            if (adresa == null) return string.Empty;
            return $"{adresa.Ulica} {adresa.Broj} {adresa.Grad}";
        }

        private void UpdateDateTime()
        {
            StatusDateTimeText.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");
        }

        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source is TabControl && MainTabControl.SelectedItem is TabItem selectedTab)
            {
                StatusTabText.Text = $"Sajam knjiga - {selectedTab.Header}";
            }
        }

        private void OpenPosetioci_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 0;
        }

        private void OpenAutori_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 1;
        }

        private void OpenKnjige_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 2;
        }

        private void OpenIzdavaci_Click(object sender, RoutedEventArgs e)
        {
            IzdavaciWindow dialog = new IzdavaciWindow(_izdavacController, _autorController, _knjigaController)
            {
                Owner = this
            };
            dialog.ShowDialog();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Podaci su sačuvani.", "Sačuvano",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            string message =
                "Sajam knjiga v1.0\n\n" +
                "Desktop informacioni sistem za upravljanje sajmom knjiga " +
                "(evidencija posetilaca, autora, knjiga i izdavača).\n\n" +
                "Autor:\n" +
                "Marko Karać (RA 14/2023) — student treće godine smera Računarstvo i automatika " +
                "na Fakultetu tehničkih nauka u Novom Sadu.";

            MessageBox.Show(message, "About", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedIndex == 0)
            {
                AddPosetilac dialog = new AddPosetilac(_posetilacController, _adresaController)
                {
                    Owner = this
                };
                dialog.ShowDialog();
            }
            else if (MainTabControl.SelectedIndex == 1)
            {
                AddAutor dialog = new AddAutor(_autorController, _adresaController)
                {
                    Owner = this
                };
                dialog.ShowDialog();
            }
            else if (MainTabControl.SelectedIndex == 2)
            {
                AddKnjiga dialog = new AddKnjiga(_knjigaController, _izdavacController)
                {
                    Owner = this
                };
                dialog.ShowDialog();
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedIndex == 0)
            {
                if (SelectedPosetilac == null)
                {
                    MessageBox.Show("Izaberite posetioca kog želite da izmenite.", "Izmena posetioca",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Posetilac? posetilac = _posetilacController.GetById(SelectedPosetilac.Id);
                if (posetilac == null) return;

                EditPosetilac dialog = new EditPosetilac(posetilac, _posetilacController, _adresaController)
                {
                    Owner = this
                };
                dialog.ShowDialog();
            }
            else if (MainTabControl.SelectedIndex == 1)
            {
                if (SelectedAutor == null)
                {
                    MessageBox.Show("Izaberite autora kog želite da izmenite.", "Izmena autora",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Autor? autor = _autorController.GetById(SelectedAutor.Id);
                if (autor == null) return;

                EditAutor dialog = new EditAutor(autor, _autorController, _adresaController)
                {
                    Owner = this
                };
                dialog.ShowDialog();
            }
            else if (MainTabControl.SelectedIndex == 2)
            {
                if (SelectedKnjiga == null)
                {
                    MessageBox.Show("Izaberite knjigu koju želite da izmenite.", "Izmena knjige",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Knjiga? knjiga = _knjigaController.GetById(SelectedKnjiga.Id);
                if (knjiga == null) return;

                EditKnjiga dialog = new EditKnjiga(knjiga, _knjigaController, _izdavacController)
                {
                    Owner = this
                };
                dialog.ShowDialog();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedIndex == 0)
            {
                if (SelectedPosetilac == null)
                {
                    MessageBox.Show("Izaberite posetioca kog želite da obrišete.", "Brisanje posetioca",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                MessageBoxResult result = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete posetioca?",
                    "Brisanje posetioca",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    int posetilacId = SelectedPosetilac.Id;

                    var vezaneKupovine = _kupovinaController.GetAll()
                        .Where(k => k.PosetilacId == posetilacId)
                        .Select(k => k.Id)
                        .ToList();

                    foreach (int kupovinaId in vezaneKupovine)
                    {
                        _kupovinaController.Delete(kupovinaId);
                    }

                    Posetilac? obrisan = _posetilacController.Delete(posetilacId);
                    if (obrisan != null)
                    {
                        DeleteAdresaIfUnused(obrisan.AdresaId);
                    }
                }
            }
            else if (MainTabControl.SelectedIndex == 1)
            {
                if (SelectedAutor == null)
                {
                    MessageBox.Show("Izaberite autora kog želite da obrišete.", "Brisanje autora",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                MessageBoxResult result = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete autora?",
                    "Brisanje autora",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    int autorId = SelectedAutor.Id;

                    var izdavaciSaSefom = _izdavacController.GetAll()
                        .Where(i => i.SefIzdavacaId == autorId)
                        .ToList();

                    foreach (Izdavac izdavac in izdavaciSaSefom)
                    {
                        izdavac.SefIzdavacaId = -1;
                        _izdavacController.Update(izdavac);
                    }

                    Autor? obrisan = _autorController.Delete(autorId);
                    if (obrisan != null)
                    {
                        DeleteAdresaIfUnused(obrisan.AdresaId);
                    }
                }
            }
            else if (MainTabControl.SelectedIndex == 2)
            {
                if (SelectedKnjiga == null)
                {
                    MessageBox.Show("Izaberite knjigu koju želite da obrišete.", "Brisanje knjige",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                MessageBoxResult result = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete knjigu?",
                    "Brisanje knjige",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    int knjigaId = SelectedKnjiga.Id;

                    var vezaneKupovine = _kupovinaController.GetAll()
                        .Where(k => k.KnjigaId == knjigaId)
                        .Select(k => k.Id)
                        .ToList();

                    foreach (int kupovinaId in vezaneKupovine)
                    {
                        _kupovinaController.Delete(kupovinaId);
                    }

                    _knjigaController.Delete(knjigaId);
                }
            }
        }

        private void DeleteAdresaIfUnused(int adresaId)
        {
            if (adresaId <= 0) return;

            bool usedByPosetilac = _posetilacController.GetAll().Any(p => p.AdresaId == adresaId);
            bool usedByAutor = _autorController.GetAll().Any(a => a.AdresaId == adresaId);

            if (!usedByPosetilac && !usedByAutor)
            {
                _adresaController.Delete(adresaId);
            }
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            // TODO: pretraga
        }
    }
}