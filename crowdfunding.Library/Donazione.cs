namespace crowdfunding.Library
{
    public class Donazione
    {
        public double Importo { get; set; }
        public DateTime Data { get; set; }
        public Donatore Donatore { get; set; }
        public Progetto Progetto { get; set; }
    }
}