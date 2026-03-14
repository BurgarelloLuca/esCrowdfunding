namespace crowdfunding.Library
{
    public class Progetto
    {
        public string Titolo { get; set; }
        public string Finalita { get; set; }
        public string Beneficiari { get; set; }
        public double ImportoRichiesto { get; set; }
        public DateTime Scadenza { get; set; }
        public string Ricompensa { get; set; }
        public List<Donazione> Donazioni { get; set; } = new List<Donazione>();
        public override string ToString()
        {
            return $"{Titolo}";
        }
        public double TotaleDonazioni()
        {
            double somma = 0;
            foreach (Donazione donazione in Donazioni)
            {
                somma += donazione.Importo;
            }
            return somma;
        }
        public double DonazioneMedia()
        {
            return TotaleDonazioni() / Donazioni.Count;
        }
    }
}