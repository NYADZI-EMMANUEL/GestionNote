namespace GestionNote.Repository.Impl
{
    using GestionNote.Entities;
    using GestionNote.Repository;
    using System.Collections.Generic;

    public class NoteRepository : INoteRepository
    {
        private readonly List<Note> _notes = new List<Note>();

        public void Insert(Note note)
        {
            _notes.Add(note);
        }

        public List<Note> SelectAll()
        {
            return new List<Note>(_notes);
        }
    }
}