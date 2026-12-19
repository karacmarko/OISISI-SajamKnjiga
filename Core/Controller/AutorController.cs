using System.Collections.Generic;
using Core.DAO;
using Core.Models;
using Core.Observer;

namespace Core.Controller
{
    public class AutorController
    {
        private readonly AutorDAO _autori;

        public AutorController()
        {
            _autori = new AutorDAO();
        }

        public List<Autor> GetAll()
        {
            return _autori.GetAll();
        }

        public Autor? GetById(int id)
        {
            return _autori.GetById(id);
        }

        public Autor Add(Autor autor)
        {
            return _autori.Add(autor);
        }

        public Autor? Update(Autor autor)
        {
            return _autori.Update(autor);
        }

        public Autor? Delete(int id)
        {
            return _autori.Delete(id);
        }

        public void Subscribe(IObserver observer)
        {
            _autori.RegisterObserver(observer);
        }
    }
}