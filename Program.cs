namespace tejtermek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tej riska = new Tej("magyar", 4.5, "igen", 20);
            Console.WriteLine(riska);
            Console.WriteLine(riska.lejarte(20)? "lejárt" : "nem járt le");
            Console.WriteLine(riska.ihatoe()? "iható" : "nem iható");
            Console.WriteLine('\n');

            Sajt camambert = new Sajt("camambert", 3, "nem", 15);
            Console.WriteLine(camambert);
            Console.WriteLine(camambert.lejarte(10) ? "lejárt" : "nem járt le");
            Console.WriteLine(camambert.ihatoe()? "iható" : "nem iható");
            Console.WriteLine('\n');

            Tejfol ujvari = new Tejfol("házi", 60, "igen", -50);
            Console.WriteLine(ujvari);
            Console.WriteLine(ujvari.lejarte(40)? "igen" : "nem");
            Console.WriteLine(ujvari.ehetoe()? "igen" : "nem");
            Console.WriteLine('\n');

            Vaj nagyikedvence = new Vaj("teavaj", 2, "nem", 120);
            Console.WriteLine(nagyikedvence);
            Console.WriteLine(nagyikedvence.lejarte(20)? "igen" : "nem");
            Console.WriteLine('\n');


            Console.ReadKey();
            
        }
    }
}
