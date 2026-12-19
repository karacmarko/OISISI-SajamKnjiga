using System.Collections.Generic;
using Core.DAO;
using Core.Models;
using Core.Observer;

namespace Core.Controller
{
    public class AdresaController
    {
        private readonly AdresaDAO _adrese;

        public AdresaController()
        {
            _adrese = new AdresaDAO();
        }

        public List<Adresa> GetAll()
        {
            return _adrese.GetAll();
        }

        public Adresa? GetById(int id)
        {
            return _adrese.GetById(id);
        }

        public Adresa Add(Adresa adresa)
        {
            return _adrese.Add(adresa);
        }

        public Adresa? Update(Adresa adresa)
        {
            return _adrese.Update(adresa);
        }

        public Adresa? Delete(int id)
        {
            return _adrese.Delete(id);
        }

        public void Subscribe(IObserver observer)
        {
            _adrese.RegisterObserver(observer);
        }
    }
}