using System.Collections.Generic;
using Core.DAO;
using Core.Models;
using Core.Observer;

namespace Core.Controller
{
    public class KupovinaController
    {
        private readonly KupovinaDAO _kupovine;

        public KupovinaController()
        {
            _kupovine = new KupovinaDAO();
        }

        public List<Kupovina> GetAll()
        {
            return _kupovine.GetAll();
        }

        public Kupovina? GetById(int id)
        {
            return _kupovine.GetById(id);
        }

        public Kupovina Add(Kupovina kupovina)
        {
            return _kupovine.Add(kupovina);
        }

        public Kupovina? Update(Kupovina kupovina)
        {
            return _kupovine.Update(kupovina);
        }

        public Kupovina? Delete(int id)
        {
            return _kupovine.Delete(id);
        }

        public void Subscribe(IObserver observer)
        {
            _kupovine.RegisterObserver(observer);
        }
    }
}