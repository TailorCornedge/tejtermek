namespace tejtermek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tej riska = new Tej("magyar", 4.5, "igen", 20, false);
            Console.WriteLine(riska);
            Console.WriteLine(riska.lejarte(20)? "lejárt" : "nem járt le");
            Console.WriteLine(riska.ihatoe()? "iható" : "nem iható");
            Console.WriteLine('\n');

            Sajt camambert = new Sajt("camambert", 3, "nem", 15, true);
            Console.WriteLine(camambert);
            Console.WriteLine(camambert.lejarte(10) ? "lejárt" : "nem járt le");
            Console.WriteLine(camambert.ihatoe() ? "iható" : "nem iható");
            //Console.WriteLine(camambert.titok_nyert); <--Jaj ne! Nem látom van-e esélye nyerni a sajtnak a boltban a hátulján! Hogyan történhetett ez??!
            Console.WriteLine(camambert.nyeremeny() ? "Gratulálunk! Nyert egy 1 éves ingyen termék kupont!" : "Sajnos nem nyert :(");
            Console.WriteLine('\n');

            Tejfol ujvari = new Tejfol("házi", 60, "igen", -50, false);
            Console.WriteLine(ujvari);
            Console.WriteLine(ujvari.lejarte(40) ? "igen" : "nem");
            Console.WriteLine(ujvari.ehetoe() ? "igen" : "nem");
            Console.WriteLine('\n');

            Vaj nagyikedvence = new Vaj("teavaj", 2, "nem", 120, false);
            Console.WriteLine(nagyikedvence);
            Console.WriteLine(nagyikedvence.lejarte(20) ? "igen" : "nem");
            Console.WriteLine('\n');

            Console.ReadKey();
            
        }
    }
}
