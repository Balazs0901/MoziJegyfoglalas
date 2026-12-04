using System;
using System.Runtime.InteropServices;
using System.Text;

namespace MoziJegyfoglalas
{
    internal class Program
    {
        // Az ülőhelyek egyszerű számozott listát alkotnak: 1, 2, ..., 20.
        // Egyetlen, EGYDIMENZIÓS tömb: false = szabad, true = foglalt.
        private static bool[] Foglalt = new bool[20];

        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("========== MOZI – HELYFOGLALÁS ==========");
                Console.WriteLine("1. Helyek megjelenítése");
                Console.WriteLine("2. Helyfoglalás");
                Console.WriteLine("3. Foglalás lemondása");
                Console.WriteLine("4. Statisztika");
                Console.WriteLine("5. Első szabad hely");
                Console.WriteLine("0. Kilépés");

                int valasztas = SzamBekeres("Választás: ");
                Console.WriteLine();

                switch (valasztas)
                {
                    case 1: HelyekKiirasa(); break;
                    case 2: Foglalas(); break;
                    case 3: Lemondas(); break;
                    case 4: Statisztika(); break;
                    case 5: ElsoSzabadHely(); break;
                    case 0: return;
                    default: Console.WriteLine("Nincs ilyen menüpont."); break;
                }
            }
        }

        // KÉSZ: biztonságos egészszám-beolvasás.
        private static int SzamBekeres(string kerdes)
        {
            int szam;
            while (true)
            {
                Console.Write(kerdes);
                if (int.TryParse(Console.ReadLine(), out szam))
                {
                    return szam;
                }
                Console.WriteLine("Egész számot adj meg!");
            }
        }

        // KÉSZ: a helyszám alapján meghatározza a jegy árát.
        // Csak az 1–20 közötti helyszámokra használjuk.
        private static int HelyAra(int helyszam)
        {
            if (helyszam <= 5) return 3000;
            if (helyszam <= 15) return 2500;
            return 2000;
        }

        // 1. FELADAT – 15 pont
        private static void HelyekKiirasa()
        {
            //Console.WriteLine("TODO: mind a 20 hely száma, O/X állapota és jegyára.");
            Console.Clear();
            for (int i = 0; i < 20; i++)
            {
                if (Foglalt[i] == false)
                {
                    Console.WriteLine($"{i+1}. hely O \nár: {HelyAra(i+1)} Ft\n_____________________");
                }
                else
                {
                    Console.WriteLine($"{i+1}. hely X \nár: {HelyAra(i+1)} Ft\n_____________________");
                }
            }
            Console.ReadLine();
            Console.Clear();
        }

        // 2. FELADAT – 25 pont
        private static void Foglalas()
        {
            //Console.WriteLine("TODO: helyszám bekérése, ellenőrzése, foglalás.");
            Console.Clear();
            Console.WriteLine("Hova szeretne ülni (1-20)");
            int hely = Convert.ToInt32(Console.ReadLine());
            if (hely > 0 && hely < 21)
            {
                if (Foglalt[hely-1] == true)
                {
                    Console.WriteLine("A hely sajnos foglalt próbáljon meg egy másik helyet");
                    Console.ReadLine();
                    Console.Clear();
                    return;
                }
                else
                {
                    Console.WriteLine($"Sikeres foglalás!{HelyAra(hely)} Ft");
                    Foglalt[hely-1] = true;
                    Console.ReadLine();
                    Console.Clear();
                    return;
                }
            }
            else
            {
                Console.WriteLine("Helytelen szám");
                Console.ReadLine();
            }
            Console.Clear();
        }

        // 3. FELADAT – 20 pont
        private static void Lemondas()
        {
            //Console.WriteLine("TODO: egy meglévő foglalás lemondása.");
            Console.Clear();
            Console.WriteLine("Melyik helyet szeretné lemondani (1-20)?");
            int hely = Convert.ToInt32(Console.ReadLine());
            if (hely > 0 && hely < 21)
            {
                if (Foglalt[hely - 1] == false)
                {
                    Console.WriteLine("A hely szabad próbáljon meg egy másik helyet");
                    Console.ReadLine();
                    Console.Clear();
                    return;
                }
                else
                {
                    Console.WriteLine("Sikeres foglalás törlés!");
                    Foglalt[hely - 1] = false;
                    Console.ReadLine();
                    Console.Clear();
                    return;
                }
            }
            else
            {
                Console.WriteLine("Helytelen szám");
                Console.ReadLine();
            }
            Console.Clear();

        }

        // 4. FELADAT – 25 pont
        private static void Statisztika()
        {
            //Console.WriteLine("TODO: foglalt/szabad helyek, bevétel és kihasználtság.");
            Console.Clear();
            double foglalt = 0;
            int szabad = 0;
            int bevetel = 0;
            for (int i = 0; i < 20; i++)
            {
                if (Foglalt[i] == true)
                {
                    foglalt += 1;
                    bevetel += HelyAra(i + 1);
                }
                else
                {
                    szabad += 1;
                }
                
            }
            double szazalek = foglalt / 20 * 100;
            Console.WriteLine($"A foglalt helyek száma: {foglalt}\nA szabad helyek száma: {szabad}\nA teljes bevétel: {bevetel}\nKihasználtság százalékban: {szazalek} %");
            Console.ReadLine();
            Console.Clear();
        }

        // 5. FELADAT – 15 pont
        private static void ElsoSzabadHely()
        {
            //Console.WriteLine("TODO: a legkisebb számú szabad hely megkeresése.");
            Console.Clear();
            int van = 0;
            for (int i = 0;i < 20; i++)
            {
                if (Foglalt[i] == false){
                    Console.WriteLine($"Az első szabad hely: {i + 1}");
                    van++;
                    Console.ReadLine();
                    Console.Clear();
                    break;
                }
            }
            if (van == 0)
            {
                Console.WriteLine("Nincs szabad hely");
                Console.ReadLine();
                Console.Clear( );
            }
            
        }
    }
}
