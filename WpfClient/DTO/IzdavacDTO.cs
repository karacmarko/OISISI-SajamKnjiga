using System.ComponentModel;
using Core.Models;

namespace WpfClient.DTO
{
    public class IzdavacDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _sifra = string.Empty;
        public string Sifra
        {
            get => _sifra;
            set
            {
                if (_sifra != value)
                {
                    _sifra = value;
                    OnPropertyChanged(nameof(Sifra));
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

        private int _sefIzdavacaId = -1;
        public int SefIzdavacaId
        {
            get => _sefIzdavacaId;
            set
            {
                if (_sefIzdavacaId != value)
                {
                    _sefIzdavacaId = value;
                    OnPropertyChanged(nameof(SefIzdavacaId));
                }
            }
        }

        private string _sefIzdavacaPrikaz = "Nije postavljen";
        public string SefIzdavacaPrikaz
        {
            get => _sefIzdavacaPrikaz;
            set
            {
                if (_sefIzdavacaPrikaz != value)
                {
                    _sefIzdavacaPrikaz = value;
                    OnPropertyChanged(nameof(SefIzdavacaPrikaz));
                }
            }
        }

        public IzdavacDTO() { }

        public IzdavacDTO(Izdavac izdavac, string sefIzdavacaPrikaz = "Nije postavljen")
        {
            Id = izdavac.Id;
            Sifra = izdavac.Sifra;
            Naziv = izdavac.Naziv;
            SefIzdavacaId = izdavac.SefIzdavacaId;
            SefIzdavacaPrikaz = sefIzdavacaPrikaz;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}