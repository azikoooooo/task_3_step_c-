using System;

class Program
{
    static void Main()
    {
        string[] suallar = new string[10]
        {
            "Dunyanin en boyuk okeani hansidir?",
            "C# proqramlasdirma dili hansi sirket terefinden yaradilib?",
            "1 byte nece bitdir?",
            "Gunes sistemi nece planetden ibaretdir?",
            "Insan bedeninde en boyuk orqan hansidir?",
            "Azerbaycan hansi qitede yerlesir?",
            "HTML ne ucun istifade olunur?",
            "En suretli quru heyvani hansidir?",
            "PI ededinin yaxin qiymeti hansidir?",
            "Kompyuterin beyni hansidir?"
        };

        string[][] cavablar = new string[10][]
        {
            new string[] {"Sakit okean", "Atlantik okeani", "Hind okeani"},
            new string[] {"Microsoft", "Google", "Apple"},
            new string[] {"8", "16", "32"},
            new string[] {"8", "9", "7"},
            new string[] {"Deri", "Urek", "Agciyer"},
            new string[] {"Asiya", "Avropa", "Afrika"},
            new string[] {"Veb sehifelerin yaradilmasi", "Verilenler bazasi", "Emeliyyat sistemi"},
            new string[] {"Gepard", "Aslan", "Pelenq"},
            new string[] {"3.14", "2.71", "1.41"},
            new string[] {"Prosessor", "Monitor", "Klaviatura"}
        };

        int[] duzgunIndex = new int[10] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

        Random rnd = new Random();
        int xal = 0;

        for (int i = 0; i < 10; i++)
        {
            string[] variantlar = new string[3];

            for (int j = 0; j < 3; j++)
            {
                variantlar[j] = cavablar[i][j];
            }

            string duzgunCavab = variantlar[duzgunIndex[i]];

            for (int j = variantlar.Length - 1; j > 0; j--)
            {
                int k = rnd.Next(j + 1);

                string temp = variantlar[j];
                variantlar[j] = variantlar[k];
                variantlar[k] = temp;
            }

            int yeniDuzgunIndex = 0;

            for (int j = 0; j < 3; j++)
            {
                if (variantlar[j] == duzgunCavab)
                {
                    yeniDuzgunIndex = j;
                }
            }

            Console.WriteLine((i + 1) + ". " + suallar[i]);

            char herf = 'A';

            for (int j = 0; j < variantlar.Length; j++)
            {
                Console.WriteLine(herf + ") " + variantlar[j]);
                herf++;
            }

            Console.Write("Cavabin: ");
            string giris = Console.ReadLine().ToUpper();
            int secim = giris[0] - 'A';

            if (secim == yeniDuzgunIndex)
            {
                Console.WriteLine("Duzgun!\n");
                xal++;
            }
            else
            {
                Console.WriteLine("Sehv! Duzgun cavab: " + duzgunCavab + "\n");
            }
        }

        Console.WriteLine("Oyun bitdi! Topladigin xal: " + xal + "/10");
    }
}