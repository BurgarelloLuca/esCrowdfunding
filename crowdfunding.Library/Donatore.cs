namespace crowdfunding.Library
{
    public class Donatore
    {
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string Email { get; set; }
        public List<Donazione> Donazioni { get; set; } = new List<Donazione>();
    }
}