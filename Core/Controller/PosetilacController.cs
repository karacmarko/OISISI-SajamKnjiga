using System.Collections.Generic;
using Core.DAO;
using Core.Models;
using Core.Observer;

namespace Core.Controller
{
    public class PosetilacController
    {
        private readonly PosetilacDAO _posetioci;

        public PosetilacController()
        {
            _posetioci = new PosetilacDAO();
        }

        public List<Posetilac> GetAll()
        {
            return _posetioci.GetAll();
        }

        public Posetilac? GetById(int id)
        {
            return _posetioci.GetById(id);
        }

        public Posetilac Add(Posetilac posetilac)
        {
            return _posetioci.Add(posetilac);
        }

        public Posetilac? Update(Posetilac posetilac)
        {
            return _posetioci.Update(posetilac);
        }

        public Posetilac? Delete(int id)
        {
            return _posetioci.Delete(id);
        }

        public void Subscribe(IObserver observer)
        {
            _posetioci.RegisterObserver(observer);
        }
    }
}