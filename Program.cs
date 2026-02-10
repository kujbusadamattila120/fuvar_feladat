namespace nemtom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> fuvar_menet = new List<string>();
            StreamReader sr = new StreamReader("fuvar.csv");
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                fuvar_menet.Add(sr.ReadLine());

            }
            sr.Close();
            //for (int i = 0; i < fuvar_menet.Count(); i++)
            //{
            //    Console.WriteLine(fuvar_menet[i]);

            //}
            //1.feladat
            Console.WriteLine($"3.feladat: {fuvar_menet.Count} fuvar");
            //2.feladat
            double osszes_bevetel = 0;
            int fuvar_szama = 0;
            for (int i = 0; i < fuvar_menet.Count(); i++)
            {
                string[] adatok = fuvar_menet[i].Split(";");
                if (adatok[0] == "6185")
                {
                    fuvar_szama++;

                    double viteldij = double.Parse(adatok[4]);
                    double borravalo = double.Parse(adatok[5]);
                    osszes_bevetel += viteldij + borravalo;
                }

            }
            Console.WriteLine($"4. feladat: 6185 azonosítójú taxis adatai:");
            Console.WriteLine($"\tFuvarok száma: {fuvar_szama}");
            Console.WriteLine($"\tBevétel: {osszes_bevetel}$");
            // 5. feladat: Fizetési módok összesítése
            Dictionary<string, int> statisztika = new Dictionary<string, int>();

            for (int i = 0; i < fuvar_menet.Count; i++)
            {
                string[] adatok = fuvar_menet[i].Split(';');
                string fizetesMod = adatok[6]; // A fizetési mód az utolsó (6.) oszlop

                if (statisztika.ContainsKey(fizetesMod))
                {
                    // Ha már benne van a szótárban, növeljük a darabszámot
                    statisztika[fizetesMod]++;
                }
                else
                {
                    // Ha még nincs benne, adjuk hozzá 1-es értékkel
                    statisztika.Add(fizetesMod, 1);
                }
            }

            Console.WriteLine("5. feladat:");
            foreach (var par in statisztika)
            {
                Console.WriteLine($"\t{par.Key}: {par.Value} fuvar");
            }
            //6.feladat
            double osszeg = 0;
            for (int i = 0; i < fuvar_menet.Count; i++)
            {
                string[] adatok = fuvar_menet[i].Split(";");
                double tavolsag = double.Parse(adatok[3]);
                osszeg += tavolsag;



            }
            double osszes_km = osszeg * 1.6;
            Console.WriteLine($"6.feladat {Math.Round(osszes_km, 2)} km");
            int leghosszabbIdotartam = 0;
            string[] leghosszabAdatok = null;
            for (int i = 0; i < fuvar_menet.Count; i++)
            {
                string[] adatok = fuvar_menet[i].Split(";");
                int aktualis_ido = int.Parse(adatok[2]);
                if (aktualis_ido > leghosszabbIdotartam)
                {
                    leghosszabbIdotartam = aktualis_ido;
                    leghosszabAdatok = adatok;
                }
                {

                }
            }
            Console.WriteLine($"7.feladat Leghosszeb fuvar: ");
            if (leghosszabAdatok != null)
            {
                double tavolsagMerfold = double.Parse(leghosszabAdatok[3]);
                double tavolsagKM = tavolsagMerfold * 1.6;
                Console.WriteLine($"\t Fuvar hossza: {leghosszabAdatok[2]}");
                Console.WriteLine($"\t TAxi azonosító: {leghosszabAdatok[0]}");
                Console.WriteLine($"\t Megtett távolság: {tavolsagMerfold} km");
                
                Console.WriteLine($"\t Vétel díj: {leghosszabAdatok[4]}");

            }
            // 8. feladat: Hibás adatok gyűjtése
            List<string> hibasSorok = new List<string>();

            for (int i = 0; i < fuvar_menet.Count; i++)
            {
                string[] adatok = fuvar_menet[i].Split(';');

                int idotartam = int.Parse(adatok[2]);
                double tavolsag = double.Parse(adatok[3].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                double viteldij = double.Parse(adatok[4].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);

                // Feltétel: idő > 0 ÉS viteldíj > 0 ÉS távolság == 0
                if (idotartam > 0 && viteldij > 0 && tavolsag == 0)
                {
                    hibasSorok.Add(fuvar_menet[i]);
                }
            }

            // SORBARENDEZÉS (LINQ nélkül, egyszerű cserés rendezéssel)
            // Az indulási időpont az adatok[1]
            for (int i = 0; i < hibasSorok.Count - 1; i++)
            {
                for (int j = i + 1; j < hibasSorok.Count; j++)
                {
                    string idopontI = hibasSorok[i].Split(';')[1];
                    string idopontJ = hibasSorok[j].Split(';')[1];

                    // Ha a korábbi időpont "nagyobb" (későbbi), mint a későbbi, megcseréljük őket
                    if (string.Compare(idopontI, idopontJ) > 0)
                    {
                        string seged = hibasSorok[i];
                        hibasSorok[i] = hibasSorok[j];
                        hibasSorok[j] = seged;
                    }
                }
            }

            // FÁJLBA ÍRÁS
            StreamWriter sw = new StreamWriter("hibak.txt", false, System.Text.Encoding.UTF8);
            sw.WriteLine("taxi_id;indulas;idotartam;tavolsag;viteldij;borravalo;fizetes_modja");
            for (int i = 0; i < hibasSorok.Count; i++)
            {
                sw.WriteLine(hibasSorok[i]);
            }
            sw.Close();

            Console.WriteLine("8. feladat: hibak.txt létrehozva.");
        }
    }
}
