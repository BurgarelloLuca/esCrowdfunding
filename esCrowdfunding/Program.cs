using crowdfunding.Library;

namespace esCrowdfunding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DonateFor portale = new DonateFor();
            Onlus o1 = new Onlus { Nome = "SaveArt", Descrizione = "Restauro opere d'arte" };
            Progetto p1 = new Progetto
            {
                Titolo = "Restauro dipinto",
                Finalita = "Restauro di un dipinto del 1600",
                Beneficiari = "Museo cittadino",
                ImportoRichiesto = 1000,
                Scadenza = DateTime.Parse("2026-12-31"),
                Ricompensa = "Biglietto inaugurazione"
            };
            o1.Progetti.Add(p1);
            Donatore d1 = new Donatore { Nome = "Luca", Email = "luca@email.com" };
            Donatore d2 = new Donatore { Nome = "Marco", Email = "marco@email.com" };
            Donazione dn1 = new Donazione { Importo = 100, Data = DateTime.Now, Donatore = d1, Progetto = p1 };
            Donazione dn2 = new Donazione { Importo = 200, Data = DateTime.Now, Donatore = d2, Progetto = p1 };
            Donazione dn3 = new Donazione { Importo = 50, Data = DateTime.Now, Donatore = d1, Progetto = p1 };
            p1.Donazioni.Add(dn1);
            p1.Donazioni.Add(dn2);
            p1.Donazioni.Add(dn3);
            d1.Donazioni.Add(dn1);
            d1.Donazioni.Add(dn3);
            d2.Donazioni.Add(dn2);
            portale.Onlus.Add(o1);
            portale.Progetti.Add(p1);
            portale.Donatori.Add(d1);
            portale.Donatori.Add(d2);
            Console.WriteLine("Totale donazioni progetto: " + p1.TotaleDonazioni());
            Console.WriteLine("Donazione media: " + p1.DonazioneMedia());
            Console.WriteLine("Totale finanziamenti Onlus: " + o1.TotaleFinanziamenti());
            Console.WriteLine("Progetti finanziati:");
            if (portale.RaggiuntoFinanziamentoRichiesto().Count == 0)
                Console.WriteLine("Nessun progetto ha raggiunto il finanziamento richiesto.");
            foreach (Progetto progetto in portale.RaggiuntoFinanziamentoRichiesto())
            {
                Console.WriteLine(progetto);
            }
            Console.WriteLine("Progetto con più donazioni: " + portale.ProgettoConPiuDonazioni());
        }
    }
}
