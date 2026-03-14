namespace crowdfunding.Library
{
    public class Onlus
    {
        public string Nome { get; set; }
        public string Descrizione { get; set; }
        public List<Progetto> Progetti { get; set; } = new List<Progetto>();
        public double TotaleFinanziamenti()
        {
            double somma = 0;
            foreach (var progetto in Progetti)
            {
                somma += progetto.TotaleDonazioni();
            }
            return somma;
        }
    }
}