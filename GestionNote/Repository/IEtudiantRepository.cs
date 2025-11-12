namespace GestionNote.Repository
{
    using GestionNote.Entities;
    using System.Collections.Generic;

    public interface IEtudiantRepository
    {
        void Insert(Etudiant etudiant);
        Etudiant? ObtenirEtudiantParId(int id);
        List<Etudiant> SelectAll();
        void SupprimerEtudiant(int id);
    }
}