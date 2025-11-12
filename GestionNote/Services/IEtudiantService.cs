namespace GestionNote.Services
{
    using GestionNote.Entities;
    using System.Collections.Generic;

    public interface IEtudiantService
    {
        void Insert(Etudiant etudiant);
        List<Etudiant> SelectAll();
        Etudiant? ObtenirEtudiantParId(int id);
        void SupprimerEtudiant(int id);
        Etudiant? AfficheMeilleurEtudiant(List<Etudiant> etudiants);
        double CalculerMoyenneDeLaClasse(List<Etudiant> etudiants);

    }
}