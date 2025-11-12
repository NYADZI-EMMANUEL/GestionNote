namespace GestionNote.Repository
{
    
    using GestionNote.Entities;
    using System.Collections.Generic;

    public interface INoteRepository
    {
        void Insert(Note note);
        List<Note> SelectAll();
    }
}