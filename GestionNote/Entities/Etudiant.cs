namespace GestionNote.Entities
{
    public class Etudiant
    {   
        private static int _compteurId = 1;
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public int Age { get; set; }

        public List<Note> Notes { get; set; } = new List<Note>();

        public Etudiant()
        {
            Id = _compteurId++;
        }

        public override string ToString()
        {
            return $"{Id,3} - {Nom} {Prenom,-20} | {Age} ans";
        }
    }
}
