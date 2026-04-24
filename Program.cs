using System.Diagnostics.Tracing;
using System.Text;
using System.Xml.Linq;

namespace telefon
{
    internal class Program
    {
        struct adat
        {
            public int adosz;
            public string nev;
            public string hazsz;
            public string sav;
            public int terulet;

            public adat(int Adosz,string Nev, string Hazsz, string Sav, int Terulet){
                adosz=Adosz;
                nev=Nev;
                hazsz=Hazsz;
                sav=Sav;
                terulet=Terulet;
            }

        }
        public static string[] tomb=new string[3];
        static void beolvas(List<adat> a)
        {
            StreamReader f = new StreamReader("utca.txt", Encoding.Default);
            string elso=f.ReadLine();
            tomb = elso.Split(" ");
            do
            {
                string sor=f.ReadLine();
                
                string[] s = sor.Split(" ");
                a.Add(new adat(int.Parse(s[0]), s[1], s[2], s[3], int.Parse(s[4])));
            }while(!f.EndOfStream);
            f.Close();
        }

        static void hany(List<adat> a)
        {
            
            Console.WriteLine("{0} adat található az állományban.",a.Count());
        }

        static void adoszam(List<adat> a)
        {
            Console.WriteLine("Kérek egy adószámot: ");
            int szam = Convert.ToInt32(Console.ReadLine());

            string igaz = "b";

            for (int i = 0; i < a.Count; i++)
            {
                if (a[i].adosz == szam)
                {
                    Console.WriteLine("{0} utca {1}", a[i].nev, a[i].hazsz);
                    igaz = "a";
                }
                
            }

           
            if (igaz=="b")
            {
                Console.WriteLine("Nem szerepel az adatállományban.");
            }
            

        }

        public static int ado(string sav, int terulet)
        {
            int adoertek = 0;
           

            if (sav=="A")
            {
                adoertek = terulet * int.Parse(tomb[0]);

            }
            if (sav=="B")
            {
                adoertek = terulet * int.Parse(tomb[1]);
            }
            if(sav=="C")
            {
                adoertek = terulet * int.Parse(tomb[2]);
            }
            return adoertek;

        }

        static void esik(List<adat> a)
        {
            int szamlalA = 0; int osszegA = 0; int segedA = 0;
            int szamlalB = 0; int osszegB = 0; int segedB = 0;
            int szamlalC = 0; int osszegC = 0; int segedC = 0;

            for (int i = 0; i < a.Count; i++)
            {
                if (a[i].sav=="A")
                {
                    szamlalA++;
                    segedA= ado(a[i].sav, a[i].terulet);
                    if (segedA >10000)
                    {
                        osszegA+= ado(a[i].sav, a[i].terulet);
                    }
                    segedA = 0;
                }
                if (a[i].sav == "B")
                {
                    szamlalB++;
                    segedB = ado(a[i].sav, a[i].terulet);
                    if (segedB > 10000)
                    {
                        osszegB += ado(a[i].sav, a[i].terulet);
                    }
                    segedB = 0;
                }
                if (a[i].sav=="C")
                {
                    szamlalC++;
                    segedC = ado(a[i].sav, a[i].terulet);
                    if (segedC > 10000)
                    {
                        osszegC += ado(a[i].sav, a[i].terulet);
                    }
                    segedC = 0;
                }
            }

            Console.WriteLine("A sávba {0} telek esik, az adó {1} Ft", szamlalA, osszegA);
            Console.WriteLine("B sávba {0} telek esik, az adó {1} Ft", szamlalB, osszegB);
            Console.WriteLine("C sávba {0} telek esik, az adó {1} Ft", szamlalC, osszegC);

        }

        static void felhaborodik(List<adat> a)
        {
            Console.WriteLine("Több sávba sorolt utcák:");
            string megy = "";
            for (int i = 0; i < a.Count-1; i++)
            {
                if (a[i].sav != a[i+1].sav && a[i].nev == a[i+1].nev)
                {
                    if (a[i].nev!=megy)
                    {

                    Console.WriteLine("{0}", a[i].nev);
                    megy = a[i].nev;
                    }

                }
                
            }
        }

        static void fizetendo(List<adat> a)
        {
            StreamWriter w = new StreamWriter("fizetendo.txt");

            for (int i = 0; i < a.Count; i++)
            {
                int osszeg = 0;
                int aktualisAdoszam = a[i].adosz;

                
                bool marVolt = false;
                for (int k = 0; k < i; k++)
                {
                    if (a[k].adosz == aktualisAdoszam)
                    {
                        marVolt = true;
                        break;
                    }
                }

                if (marVolt)
                    continue;

                
                for (int j = 0; j < a.Count; j++)
                {
                    if (a[j].adosz == aktualisAdoszam)
                    {
                        osszeg += ado(a[j].sav, a[j].terulet);
                    }
                }

                if (osszeg < 10000)
                    osszeg = 0;

                w.WriteLine("{0} {1}", aktualisAdoszam, osszeg);
            }

            w.Close();

        }
        static void Main(string[] args)
        {
            List<adat> kiir=new List<adat>();
            beolvas(kiir);
            hany(kiir);
            adoszam(kiir);
            esik(kiir);
            felhaborodik(kiir);
            fizetendo(kiir);
        }
    }
}
