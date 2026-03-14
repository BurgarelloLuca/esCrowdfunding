namespace crowdfunding.Library
{
    public class DonateFor
    {
        public List<Onlus> Onlus { get; set; } = new List<Onlus>();
        public List<Progetto> Progetti { get; set; } = new List<Progetto>();
        public List<Donatore> Donatori { get; set; } = new List<Donatore>();
        public List<Progetto> RaggiuntoFinanziamentoRichiesto()
        {
            List<Progetto> raggiunti = new List<Progetto>();
            foreach (Progetto progetto in Progetti)
            {
                if (progetto.TotaleDonazioni() >= progetto.ImportoRichiesto)
                    raggiunti.Add(progetto);
            }
            return raggiunti;
        }

        public Progetto ProgettoConPiuDonazioni()
        {
            Progetto progettoMax = Progetti[0];
            foreach (Progetto progetto in Progetti)
            {
                if (progetto.Donazioni.Count >= progettoMax.Donazioni.Count)
                    progettoMax = progetto;
            }
            return progettoMax;
        }
    }
}
