namespace GestionNote.Services
{
    using GestionNote.Entities;
    using System.Collections.Generic;

    public interface INoteService
    {
        void Insert(Note note);
        List<Note> SelectAll();
        Appreciation Apprecier(double  valeur);
    }
}