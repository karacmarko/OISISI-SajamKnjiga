using System.Collections.Generic;
using Core.DAO;
using Core.Models;
using Core.Observer;

namespace Core.Controller
{
    public class IzdavacController
    {
        private readonly IzdavacDAO _izdavaci;

        public IzdavacController()
        {
            _izdavaci = new IzdavacDAO();
        }

        public List<Izdavac> GetAll()
        {
            return _izdavaci.GetAll();
        }

        public Izdavac? GetById(int id)
        {
            return _izdavaci.GetById(id);
        }

        public Izdavac Add(Izdavac izdavac)
        {
            return _izdavaci.Add(izdavac);
        }

        public Izdavac? Update(Izdavac izdavac)
        {
            return _izdavaci.Update(izdavac);
        }

        public Izdavac? Delete(int id)
        {
            return _izdavaci.Delete(id);
        }

        public void Subscribe(IObserver observer)
        {
            _izdavaci.RegisterObserver(observer);
        }
    }
}