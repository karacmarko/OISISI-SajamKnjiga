using System;
using System.ComponentModel;
using Core.Models;

namespace WpfClient.DTO
{
    public class PosetilacDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _ime = string.Empty;
        public string Ime
        {
            get => _ime;
            set
            {
                if (_ime != value)
                {
                    _ime = value;
                    OnPropertyChanged(nameof(Ime));
                }
            }
        }

        private string _prezime = string.Empty;
        public string Prezime
        {
            get => _prezime;
            set
            {
                if (_prezime != value)
                {
                    _prezime = value;
                    OnPropertyChanged(nameof(Prezime));
                }
            }
        }

        private DateTime? _datumRodjenja;
        public DateTime? DatumRodjenja
        {
            get => _datumRodjenja;
            set
            {
                if (_datumRodjenja != value)
                {
                    _datumRodjenja = value;
                    OnPropertyChanged(nameof(DatumRodjenja));
                }
            }
        }

        private int _adresaId;
        public int AdresaId
        {
            get => _adresaId;
            set
            {
                if (_adresaId != value)
                {
                    _adresaId = value;
                    OnPropertyChanged(nameof(AdresaId));
                }
            }
        }

        private string _adresaPrikaz = string.Empty;
        public string AdresaPrikaz
        {
            get => _adresaPrikaz;
            set
            {
                if (_adresaPrikaz != value)
                {
                    _adresaPrikaz = value;
                    OnPropertyChanged(nameof(AdresaPrikaz));
                }
            }
        }

        private string _kontaktTelefon = string.Empty;
        public string KontaktTelefon
        {
            get => _kontaktTelefon;
            set
            {
                if (_kontaktTelefon != value)
                {
                    _kontaktTelefon = value;
                    OnPropertyChanged(nameof(KontaktTelefon));
                }
            }
        }

        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set
            {
                if (_email != value)
                {
                    _email = value;
                    OnPropertyChanged(nameof(Email));
                }
            }
        }

        private string _brojClanskeKarte = string.Empty;
        public string BrojClanskeKarte
        {
            get => _brojClanskeKarte;
            set
            {
                if (_brojClanskeKarte != value)
                {
                    _brojClanskeKarte = value;
                    OnPropertyChanged(nameof(BrojClanskeKarte));
                }
            }
        }

        private int _trenutnaGodinaClanstva = 1;
        public int TrenutnaGodinaClanstva
        {
            get => _trenutnaGodinaClanstva;
            set
            {
                if (_trenutnaGodinaClanstva != value)
                {
                    _trenutnaGodinaClanstva = value;
                    OnPropertyChanged(nameof(TrenutnaGodinaClanstva));
                }
            }
        }

        private StatusPosetioca _status = StatusPosetioca.Redovan;
        public StatusPosetioca Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged(nameof(Status));
                }
            }
        }

        private double _prosecnaOcena;
        public double ProsecnaOcena
        {
            get => _prosecnaOcena;
            set
            {
                if (_prosecnaOcena != value)
                {
                    _prosecnaOcena = value;
                    OnPropertyChanged(nameof(ProsecnaOcena));
                }
            }
        }

        public PosetilacDTO() { }

        public PosetilacDTO(Posetilac posetilac, string adresaPrikaz = "")
        {
            Id = posetilac.Id;
            Ime = posetilac.Ime;
            Prezime = posetilac.Prezime;
            DatumRodjenja = posetilac.DatumRodjenja;
            AdresaId = posetilac.AdresaId;
            AdresaPrikaz = adresaPrikaz;
            KontaktTelefon = posetilac.KontaktTelefon;
            Email = posetilac.Email;
            BrojClanskeKarte = posetilac.BrojClanskeKarte;
            TrenutnaGodinaClanstva = posetilac.TrenutnaGodinaClanstva;
            Status = posetilac.Status;
            ProsecnaOcena = posetilac.ProsecnaOcena;
        }

        public Posetilac ToPosetilac()
        {
            return new Posetilac(
                Id,
                Ime,
                Prezime,
                DatumRodjenja ?? DateTime.Today,
                AdresaId,
                KontaktTelefon,
                Email,
                BrojClanskeKarte,
                TrenutnaGodinaClanstva,
                Status,
                ProsecnaOcena
            );
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}