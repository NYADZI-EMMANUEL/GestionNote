namespace GestionNote.Services.Impl
{
    using GestionNote.Entities;
    using GestionNote.Repository;
    using GestionNote.Services;
    using System.Collections.Generic;

    public class NoteService : INoteService
    {
        private readonly INoteRepository _noteRepository;

        public NoteService(INoteRepository noteRepository)
        {
            _noteRepository = noteRepository;
        }

        public void Insert(Note note)
        {
            _noteRepository.Insert(note);
        }

        public List<Note> SelectAll()
        {
            return _noteRepository.SelectAll();
        }
        public Appreciation Apprecier(double note)
        {
            if (note == 20)
                return Appreciation.Excellent;
            else if (note >= 16)
                return Appreciation.TresBien;
            else if (note >= 14)
                return Appreciation.Bien;
            else if (note >= 12)
                return Appreciation.AssezBien;
            else if (note >= 10)
                return Appreciation.Passable;
            else
                return Appreciation.Insuffisant;
        }

    }
}