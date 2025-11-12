namespace GestionNote.Repository.Impl
{
    using GestionNote.Entities;
    using GestionNote.Repository;
    using System.Collections.Generic;
    using System.Linq;

    public class EtudiantRepository : IEtudiantRepository
    {
        private readonly List<Etudiant> _etudiants = new List<Etudiant>();

        public void Insert(Etudiant etudiant)
        {
            _etudiants.Add(etudiant);
        }

        public Etudiant? ObtenirEtudiantParId(int id)=>_etudiants.FirstOrDefault(e => e.Id == id);
        public List<Etudiant> SelectAll()=>_etudiants;
        public void SupprimerEtudiant(int id)
        {
            var etudiant = ObtenirEtudiantParId(id);
            if (etudiant != null)
            {
                _etudiants.Remove(etudiant);
            }
        }
    }
}