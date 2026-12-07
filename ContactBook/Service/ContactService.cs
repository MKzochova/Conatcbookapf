using ContactBook.Entities;
using ContactBook.Interface.Repositories;
using ContactBook.Interface.Services;
using Microsoft.EntityFrameworkCore;

namespace ContactBook.Service
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _contactRepository;

        public ContactService(AppDbContext context, IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        public Contact Add(Contact contact)
        {

            var book = new Contact();
            book.FirstName = contact.FirstName;
            book.LastName = contact.LastName;
            book.Email = contact.Email;
            book.Phone = contact.Phone;
            book.FullName = contact.FirstName + " " + contact.LastName;

            _contactRepository.Add(book);

            return contact;
        }

        public bool Delete(int id)
        {
            var entity = _contactRepository.GetById(id);
            if (entity != null)
            {
                _contactRepository.Delete(entity);
                return true;
            }
            return false;
        }

        public List<Contact> GetAll()
        {
            var contacts = _contactRepository.GetAll();
            return contacts;
        }

        public Contact GetById(int id)
        {
            /*
            var book = _context.Contacts
                .Include(c => c.Notes)
                .FirstOrDefault(x => x.Id == id);

            if (book == null)
            {
                return new Contact();
            }
            return book;
            */

        }

        public Contact Update(Contact contact)
        {
            var entity = _contactRepository.GetById(contact.Id);

            if (entity == null)
            {
                entity.FirstName = contact.FirstName;
                entity.LastName = contact.LastName;
                entity.Email = contact.Email;
                entity.Phone = contact.Phone;
                entity.FullName = contact.FirstName + " " + contact.LastName;

                _contactRepository.Update(entity);
            }

            return contact ;
        }

        public void AddNote(Note note)
        {
            _context.Notes.Add(note);
            _context.SaveChanges();
        }

        public void DeleteNote(int noteId)
        {
            var note = _context.Notes.FirstOrDefault(n => n.Id == noteId);
            if (note != null)
            {
                _context.Notes.Remove(note);
                _context.SaveChanges();
            }
        }

        public Note GetNoteById(int noteId)
        {
            return _context.Notes.FirstOrDefault(n => n.Id == noteId);
        }

        public void UpdateNote(Note note)
        {
            _context.Notes.Update(note);
            _context.SaveChanges();
        }
    }
}
