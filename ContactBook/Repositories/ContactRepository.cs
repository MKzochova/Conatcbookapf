using ContactBook.Entities;
using ContactBook.Interface.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ContactBook.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly AppDbContext _context;

        public ContactRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Contact contact)
        {
            _context.Contacts.Add(contact);
            _context.SaveChanges();
        }

        public void Delete(Contact contact)
        {
            _context.Contacts.Remove(contact);
            _context.SaveChanges();
        }

        public List<Contact> GetAll()
        {
            {
                var contacts = _context.Contacts.ToList();
                return contacts;
            }
        }

        public Contact ? GetDetail(int id)
        {
            return _context.Contacts
                .Include(c => c.Notes)
                .Include(c => c.ContactTags)
                .ThenInclude(ct => ct.Tag)
                .FirstOrDefault();
        }

        public Contact? GetById(int id)
        {
            var contact = _context.Contacts.FirstOrDefault(x => x.Id == id);
            return contact;
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public void Update(Contact contact)
        {
            _context.Contacts.Update(contact);
            _context.SaveChanges();
        }
    }
}
