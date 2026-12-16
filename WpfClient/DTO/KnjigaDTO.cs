using System.ComponentModel;
using Core.Models;

namespace WpfClient.DTO
{
    public class KnjigaDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _isbn = string.Empty;
        public string ISBN
        {
            get => _isbn;
            set
            {
                if (_isbn != value)
                {
                    _isbn = value;
                    OnPropertyChanged(nameof(ISBN));
                }
            }
        }

        private string _naziv = string.Empty;
        public string Naziv
        {
            get => _naziv;
            set
            {
                if (_naziv != value)
                {
                    _naziv = value;
                    OnPropertyChanged(nameof(Naziv));
                }
            }
        }

        private string _zanr = string.Empty;
        public string Zanr
        {
            get => _zanr;
            set
            {
                if (_zanr != value)
                {
                    _zanr = value;
                    OnPropertyChanged(nameof(Zanr));
                }
            }
        }

        private int _godinaIzdanja;
        public int GodinaIzdanja
        {
            get => _godinaIzdanja;
            set
            {
                if (_godinaIzdanja != value)
                {
                    _godinaIzdanja = value;
                    OnPropertyChanged(nameof(GodinaIzdanja));
                }
            }
        }

        private double _cena;
        public double Cena
        {
            get => _cena;
            set
            {
                if (_cena != value)
                {
                    _cena = value;
                    OnPropertyChanged(nameof(Cena));
                }
            }
        }

        private int _brojStrana;
        public int BrojStrana
        {
            get => _brojStrana;
            set
            {
                if (_brojStrana != value)
                {
                    _brojStrana = value;
                    OnPropertyChanged(nameof(BrojStrana));
                }
            }
        }

        private int _izdavacId;
        public int IzdavacId
        {
            get => _izdavacId;
            set
            {
                if (_izdavacId != value)
                {
                    _izdavacId = value;
                    OnPropertyChanged(nameof(IzdavacId));
                }
            }
        }

        public KnjigaDTO() { }

        public KnjigaDTO(Knjiga knjiga)
        {
            Id = knjiga.Id;
            ISBN = knjiga.ISBN;
            Naziv = knjiga.Naziv;
            Zanr = knjiga.Zanr;
            GodinaIzdanja = knjiga.GodinaIzdanja;
            Cena = knjiga.Cena;
            BrojStrana = knjiga.BrojStrana;
            IzdavacId = knjiga.IzdavacId;
        }

        public Knjiga ToKnjiga()
        {
            return new Knjiga(
                Id,
                ISBN,
                Naziv,
                Zanr,
                GodinaIzdanja,
                Cena,
                BrojStrana,
                IzdavacId
            );
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}