using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestWinFormsApp.DAL;
using TestWinFormsApp.Model;

namespace TestWinFormsApp.BAL
{
    internal class Service
    {
        private readonly Repository _repository;

        public Service()
        {
            _repository = new Repository();
        }

        public string AddContact(Contact contact)
        {
            return _repository.AddContact(contact);
        }

        public string UpdateContact(Contact contact)
        {
            return _repository.UpdateContact(contact);
        }

        public string DeleteContact(int contactID)
        {
            return _repository.DeleteContact(contactID);
        }

        public List<Contact> GetAllContacts()
        {
            return _repository.GetAllContacts();
        }

        public List<Country> GetAllCountries()
        {
            return _repository.GetAllCountries();
        }

        public Contact GetContactById(int contactID)
        {
            return _repository.GetContactById(contactID);
        }
    }
}
