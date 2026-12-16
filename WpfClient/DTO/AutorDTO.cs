using System;
using System.ComponentModel;
using Core.Models;

namespace WpfClient.DTO
{
    public class AutorDTO : INotifyPropertyChanged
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

        private string _telefon = string.Empty;
        public string Telefon
        {
            get => _telefon;
            set
            {
                if (_telefon != value)
                {
                    _telefon = value;
                    OnPropertyChanged(nameof(Telefon));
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

        private string _brojLicneKarte = string.Empty;
        public string BrojLicneKarte
        {
            get => _brojLicneKarte;
            set
            {
                if (_brojLicneKarte != value)
                {
                    _brojLicneKarte = value;
                    OnPropertyChanged(nameof(BrojLicneKarte));
                }
            }
        }

        private int _godineIskustva;
        public int GodineIskustva
        {
            get => _godineIskustva;
            set
            {
                if (_godineIskustva != value)
                {
                    _godineIskustva = value;
                    OnPropertyChanged(nameof(GodineIskustva));
                }
            }
        }

        public AutorDTO() { }

        public AutorDTO(Autor autor, string adresaPrikaz = "")
        {
            Id = autor.Id;
            Ime = autor.Ime;
            Prezime = autor.Prezime;
            DatumRodjenja = autor.DatumRodjenja;
            AdresaId = autor.AdresaId;
            AdresaPrikaz = adresaPrikaz;
            Telefon = autor.Telefon;
            Email = autor.Email;
            BrojLicneKarte = autor.BrojLicneKarte;
            GodineIskustva = autor.GodineIskustva;
        }

        public Autor ToAutor()
        {
            return new Autor(
                Id,
                Ime,
                Prezime,
                DatumRodjenja ?? DateTime.Today,
                AdresaId,
                Telefon,
                Email,
                BrojLicneKarte,
                GodineIskustva
            );
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}