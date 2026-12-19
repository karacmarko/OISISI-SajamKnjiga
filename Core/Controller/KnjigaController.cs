using System.Collections.Generic;
using Core.DAO;
using Core.Models;
using Core.Observer;

namespace Core.Controller
{
    public class KnjigaController
    {
        private readonly KnjigaDAO _knjige;

        public KnjigaController()
        {
            _knjige = new KnjigaDAO();
        }

        public List<Knjiga> GetAll()
        {
            return _knjige.GetAll();
        }

        public Knjiga? GetById(int id)
        {
            return _knjige.GetById(id);
        }

        public Knjiga Add(Knjiga knjiga)
        {
            return _knjige.Add(knjiga);
        }

        public Knjiga? Update(Knjiga knjiga)
        {
            return _knjige.Update(knjiga);
        }

        public Knjiga? Delete(int id)
        {
            return _knjige.Delete(id);
        }

        public void Subscribe(IObserver observer)
        {
            _knjige.RegisterObserver(observer);
        }
    }
}