using ContactBook.Entities;

namespace ContactBook.Interface.Services
{
    public interface IContactService
    {
        List<Contact> GetAll();
        Contact GetById(int id);
        Contact Add(Contact contact);
        Contact Update(Contact contact);
        bool Delete(int id);

        void AddNote(Note note);
        void DeleteNote(int noteId);
        Note GetNoteById(int noteId);
        void UpdateNote(Note note);
    }
}
