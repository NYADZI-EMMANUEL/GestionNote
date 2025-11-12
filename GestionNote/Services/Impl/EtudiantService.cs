// namespace GestionNote.Services.Impl
// {
//     using GestionNote.Entities;
//     using GestionNote.Repository;
//     using GestionNote.Services;
//     using System.Collections.Generic;


//     public class EtudiantService : IEtudiantService
//     {
//         private readonly IEtudiantRepository _etudiantRepository;

//         public EtudiantService(IEtudiantRepository etudiantRepository)
//         {
//             _etudiantRepository = etudiantRepository;
//         }

//         public Etudiant? AfficheMeilleurEtudiant(List<Etudiant> etudiants)
//         {
//             throw new NotImplementedException();
//         }

//         public void Insert(Etudiant etudiant)
//         {
//             _etudiantRepository.Insert(etudiant);
//         }

//         public Etudiant? ObtenirEtudiantParId(int id)
//         {
//             throw new NotImplementedException();
//         }

//         public List<Etudiant> SelectAll()
//         {
//             return _etudiantRepository.SelectAll();
//         }

//         public void SupprimerEtudiant(int id)
//         {
//             throw new NotImplementedException();
//         }
//         public double CalculerMoyenneDeLaClasse(List<Etudiant> etudiants)
//         {
//             throw new NotImplementedException();
//         }
//     }
// }

namespace GestionNote.Services.Impl
{
    using GestionNote.Entities;
    using GestionNote.Repository;
    using GestionNote.Services;
    using System.Collections.Generic;
    using System.Linq;

    public class EtudiantService : IEtudiantService
    {
        private readonly IEtudiantRepository _etudiantRepository;

        public EtudiantService(IEtudiantRepository etudiantRepository)
        {
            _etudiantRepository = etudiantRepository;
        }

        public void Insert(Etudiant etudiant)
        {
            _etudiantRepository.Insert(etudiant);
        }

        public List<Etudiant> SelectAll()
        {
            return _etudiantRepository.SelectAll();
        }

        public Etudiant? ObtenirEtudiantParId(int id)
        {
            return _etudiantRepository.ObtenirEtudiantParId(id);
        }

        public void SupprimerEtudiant(int id)
        {
            _etudiantRepository.SupprimerEtudiant(id);
        }

        public Etudiant? AfficheMeilleurEtudiant(List<Etudiant> etudiants)
        {
            if (etudiants == null || etudiants.Count == 0)
                return null;
            var avecNotes = etudiants.Where(e => e.Notes.Count > 0);
            if (!avecNotes.Any())
                return null;

            return avecNotes
                .OrderByDescending(e => e.Notes.Average(n => n.Valeur))
                .FirstOrDefault();
        }

        public double CalculerMoyenneDeLaClasse(List<Etudiant> etudiants)
        {
            if (etudiants == null || etudiants.Count == 0)
                return 0;

            var toutesLesNotes = etudiants.SelectMany(e => e.Notes);
            if (!toutesLesNotes.Any())
                return 0;

            return toutesLesNotes.Average(n => n.Valeur);
        }
    }
}
