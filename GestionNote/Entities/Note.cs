namespace GestionNote.Entities
{
    public class Note
    {
        public int Id { get; set; }
        public double Valeur { get; set; }
        public Appreciation Appreciation { get; set; }

        

        public override string ToString()
        {
            return $"Note: {Valeur,5} | Appreciation: {Appreciation}";
        }
        
    }
}