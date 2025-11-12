/*1. Ajouter un etudiant
2. Afficher les Etudiant
3. Ajouter une note à un etudiant
4. Afficher les notes un etudiant avec l’appreciation
5. Supprimer un Etudiant
6.Afficher le Meilleur etudiants
7. Afficher la moyenne de la classe
8. Quitter*/

namespace GestionNote.View
{
    using GestionNote.Entities;
    using GestionNote.Services;
    using System;
    using System.Collections.Generic;

    public class ConsoleView
    {
        private readonly IEtudiantService _etudiantService;
        private readonly INoteService _noteService;

        public ConsoleView(IEtudiantService etudiantService, INoteService noteService)
        {
            _etudiantService = etudiantService;
            _noteService = noteService;

        }

        public void AfficherMenu()
        {
            Console.WriteLine("======Menu Gestion des Notes:======");
            Console.WriteLine("1. Ajouter un etudiant");
            Console.WriteLine("2. Afficher les Etudiant");
            Console.WriteLine("3. Ajouter une note à un etudiant");
            Console.WriteLine("4. Afficher les notes un etudiant avec l’appreciation");
            Console.WriteLine("5. Supprimer un Etudiant");
            Console.WriteLine("6. Afficher le Meilleur etudiants");
            Console.WriteLine("7. Afficher la moyenne de la classe");
            Console.WriteLine("8. Quitter");
        }

        private void AjouterEtudiant()
        {
            Console.Write("Entrez le nom de l'étudiant: ");
            string nom = Console.ReadLine() ?? string.Empty;

            Console.Write("Entrez le prénom de l'étudiant: ");
            string prenom = Console.ReadLine() ?? string.Empty;

            Console.Write("Entrez l'âge de l'étudiant: ");
            int age = int.Parse(Console.ReadLine() ?? "0");
            if (age <= 0 || age > 35)
            {
                Console.WriteLine("L'âge doit être un nombre positif.");
                return;
            } else
            {
                Etudiant etudiant = new Etudiant
                {
                    Nom = nom,
                    Prenom = prenom,
                    Age = age
                };

                _etudiantService.Insert(etudiant);
                Console.WriteLine("Étudiant ajouté avec succès !");
            
            }
        }
        private void AfficherEtudiants()
        {
            List<Etudiant> etudiants = _etudiantService.SelectAll();
            foreach (var etudiant in etudiants)
            {
                Console.WriteLine(etudiant.ToString());
            }
        }

        private void AjouterNote()
        {
            AfficherEtudiants();
            Console.Write("Entrez l'ID de l'étudiant: ");
            int id= int.Parse(Console.ReadLine() ?? "0");
            Etudiant? etudiant = _etudiantService.ObtenirEtudiantParId(id);
            if (etudiant != null)
            {
                Console.Write("Entrez la note à ajouter (0-20): ");
                double valeur = double.Parse(Console.ReadLine() ?? "0");
                if (valeur < 0 || valeur > 20)
                {
                    Console.WriteLine("La note doit être comprise entre 0 et 20.");
                    return;
                }
                else
                {
                    Note note = new Note
                    {
                        Valeur = valeur,
                        Appreciation= _noteService.Apprecier(valeur)
                    };  
                    etudiant.Notes.Add(note);

                    Console.WriteLine("Note ajoutée avec succès !");
                }
                
                
            }
            else
            {
                Console.WriteLine("Étudiant non trouvé.");
            }

        }
        private void AfficherNotesAvecAppreciation()
        {
            AfficherEtudiants();
            Console.Write("Entrez l'ID de l'étudiant: ");
            int id = int.Parse(Console.ReadLine() ?? "0");
            Etudiant? etudiant = _etudiantService.ObtenirEtudiantParId(id);
            if (etudiant != null)
            {
                Console.WriteLine($"Notes pour {etudiant.Nom} {etudiant.Prenom}:");
                foreach (var note in etudiant.Notes)
                {
                    Appreciation appreciation = _noteService.Apprecier(note.Valeur);
                    Console.WriteLine($"Note: {note.Valeur}, Appréciation: {appreciation}");
                }
            }
            else
            {
                Console.WriteLine("Étudiant non trouvé.");
            }
        }

        private void SupprimerEtudiant()
        {
            AfficherEtudiants();
            Console.Write("Entrez l'ID de l'étudiant à supprimer: ");
            int id = int.Parse(Console.ReadLine() ?? "0");
            _etudiantService.SupprimerEtudiant(id);
            Console.WriteLine("Étudiant supprimé avec succès !");
        }

        private void AfficherMeilleurEtudiant()
        {
            List<Etudiant> etudiants = _etudiantService.SelectAll();
            Etudiant? meilleurEtudiant = _etudiantService.AfficheMeilleurEtudiant(etudiants);
            if (meilleurEtudiant != null)
            {
                Console.WriteLine("Le meilleur étudiant est:");
                Console.WriteLine(meilleurEtudiant.ToString());
            }
            else
            {
                Console.WriteLine("Aucun étudiant trouvé.");
            }
        }

        private void AfficherMoyenneDeLaClasse()
        {
            List<Etudiant> etudiants = _etudiantService.SelectAll();
            double moyenne = _etudiantService.CalculerMoyenneDeLaClasse(etudiants);
            Console.WriteLine($"La moyenne de la classe est: {moyenne:F2}");
        }

        

        


        public void Afficher()
        {
            int choix;
            do
            {
                AfficherMenu();
                Console.Write("Choisissez une option: ");
                choix = int.Parse(Console.ReadLine() ?? "0");

                switch (choix)
                {
                    case 1:
                        AjouterEtudiant();

                        break;
                    case 2:
                        AfficherEtudiants();
                        break;
                    case 3:
                        AjouterNote();
                        break;
                    case 4:
                        AfficherNotesAvecAppreciation();
                        break;
                    case 5:
                        SupprimerEtudiant();
                        break;
                    case 6:
                           AfficherMeilleurEtudiant();  
                        break;
                    case 7:
                        AfficherMoyenneDeLaClasse();
                        break;
                    case 8:
                        Console.WriteLine("Quitter le programme.");
                        break;
                    default:
                        Console.WriteLine("Option non reconnue. Veuillez réessayer.");
                        break;
                }

            } while (choix != 8);
        }
    }
}