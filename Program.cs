namespace suranyisz2
{
    internal class Program
    {
        static void F1()
        {
            Console.WriteLine("Hello, world!");
        }
        static void F2() 
        {
            Console.Write("Kérlek add meg a neved: ");
            string name = Console.ReadLine();
            Console.WriteLine($"Szia, {name}");
        }
        static void F3()
        {
            Console.WriteLine("Kérlek adj meg egy szamomt: ");
            int number = Int32.Parse(Console.ReadLine());
            Console.WriteLine($"A számod kérszerese: {number * 2}");
        }
        static void F4()
        {
            Console.Write("Kérlek adj meg egy számot: ");
            int number = Int32.Parse(Console.ReadLine());
            Console.Write("Kérlek adj meg egy másik számot: ");
            int number2 = Int32.Parse(Console.ReadLine());
            if (number2 == 0)
            {
                while (number2 == 0)
                {
                    Console.Write("Kérlek adj meg egy másik számot: ");
                    number2 = Int32.Parse(Console.ReadLine());
                }
            }
            else
            {
                Console.WriteLine($"A számok összege: {number + number2}");
                Console.WriteLine($"A különbsége összege: {number - number2}");
                Console.WriteLine($"A szorzata összege: {number * number2}");
                Console.WriteLine($"A különbsége összege: {number / number2}");
            }
        }
        static void F5()
        {
            Console.Write("Kérlek adj meg egy számot: ");
            int number = Int32.Parse(Console.ReadLine());
            Console.Write("Kérlek adj meg egy másik számot: ");
            int number2 = Int32.Parse(Console.ReadLine());
            if (number > number2)
            {
                Console.WriteLine($"A nagyobb szám: {number}");
            }
            else if (number < number2)
            {
                Console.WriteLine($"A nagyobb szám: {number2}");
            }
            else
            {
                Console.WriteLine("A két szám eggyenlő");
            }
        }
        static void F6()
        {
            Console.Write("Kérlek adj meg egy számot: ");
            int number = Int32.Parse(Console.ReadLine());
            Console.Write("Kérlek adj meg egy másik számot: ");
            int number2 = Int32.Parse(Console.ReadLine());
            Console.Write("Kérlek adj meg egy másik számot: ");
            int number3 = Int32.Parse(Console.ReadLine());
            if(number < number3 && number < number2)
            {
                Console.WriteLine($"A legkissebb szám {number}");
            }
            else if(number2 < number3 && number2 < number)
            {
                Console.WriteLine($"A legkissebb szám: {number2}");
            }
            else if (number3 < number2 && number3 < number) 
            {
                Console.WriteLine($"A legkissebb szám: {number3}");
            }

        }
        static void F7()
        {
            Console.Write("Kérlek adj meg egy számot: ");
            int a = Int32.Parse(Console.ReadLine());
            Console.Write("Kérlek adj meg egy másik számot: ");
            int b = Int32.Parse(Console.ReadLine());
            Console.Write("Kérlek adj meg egy másik számot: ");
            int c = Int32.Parse(Console.ReadLine());
            if (a < (b + c) && b < (a+c) && c <(b+a))
            {
                Console.WriteLine("A háromszög szerkeszthető");
            }
            else
            {
                Console.WriteLine("A háromszög nem szerkeszthető");
            }
        }
        static void F8()
        {
            Console.Write("Kérlek adj meg egy számot: ");
            int number = Int32.Parse(Console.ReadLine());
            Console.Write("Kérlek adj meg egy másik számot: ");
            int number2 = Int32.Parse(Console.ReadLine());
            double aritmetical = (number + number2) / 2.0;
            double geometrical = Math.Sqrt(number * number2);
            Console.WriteLine($"A kétszám számtani közepe: {aritmetical}");
            Console.WriteLine($"A kétszám mértani közepe: {geometrical}");
        }
        static void F9()
        {
            Console.Write("Kérlek adj meg egy számot: ");
            int a = Int32.Parse(Console.ReadLine());
            Console.Write("Kérlek adj meg egy másik számot: ");
            int b = Int32.Parse(Console.ReadLine());
            Console.Write("Kérlek adj meg egy másik számot: ");
            int c = Int32.Parse(Console.ReadLine());

            double d = Math.Sqrt(b^2-4*a*c);
            if (d > 0)
            {
                Console.WriteLine("Az egyenlet megoldható két valós gyökkel");
            }
            else if (d < 0)
            {
                Console.WriteLine("az egyenletnek nincs megoldása");
            }
            else 
            {
                Console.WriteLine("az egyenletnek egy megoldása van");
            }
            
        }
        static void F10() 
        {
            Console.Write("Kérlek adj meg egy számot: ");
            int a = Int32.Parse(Console.ReadLine());
            Console.Write("Kérlek adj meg egy másik számot: ");
            int b = Int32.Parse(Console.ReadLine());
            Console.Write("Kérlek adj meg egy másik számot: ");
            int c = Int32.Parse(Console.ReadLine());

            double d = Math.Sqrt(b ^ 2 - 4 * a * c);
            if (d > 0)
            {
                Console.WriteLine($"Az egyenlet megoldható két valós gyökkel x1: {(-b+d)/(2*a)} x2: {(b-d)/(2*a)}");
            }
            else if(d == 0)
            {
                Console.WriteLine($"az egyenletnek egy megoldása van x:{b/(2*a)}");
            }
            else
            {
                Console.WriteLine("Az egyenletnek nincs megoldása");
            }
        }
        static void F12()
        {
            Console.Write("Téglatest hossza: ");

            double h = double.Parse(Console.ReadLine());

            Console.Write("Téglatest szélessége: ");

            double sz = double.Parse(Console.ReadLine());

            Console.Write("Téglatest magassága: ");

            double m = double.Parse(Console.ReadLine());

            double te = h * m * sz;
            double f = 2 * ((h * m) + (m * sz) + (sz * h));

            Console.WriteLine($"A téglatest felszíne {f}.");
            Console.WriteLine($"A téglatest térfogata {te}.");
        }
        static void F13()
        {
            Console.Write("Kör átmérője: ");

            double d = double.Parse(Console.ReadLine());
            double r = d / 2;

            double r2 = Math.Pow(r, 2);

            double k = r * Math.PI * 2;
            double t = r2 * Math.PI;

            Console.WriteLine($"A kör kerülete: {Math.Round(k, 2)}");
            Console.WriteLine($"A kör területe: {Math.Round(t, 2)}");
        }
        static void F14()
        {
            Console.Write("Körív sugara: ");

            double R = double.Parse(Console.ReadLine());

            Console.Write("Középponti szög: ");

            double fok = double.Parse(Console.ReadLine());

            double cikkT = (fok / 360) * Math.Pow(R, 2) * Math.PI;
            double ivK = (fok / 360) * (2 * R) * Math.PI;

            Console.WriteLine($"A körcikk területe: {Math.Round(cikkT, 2)}");
            Console.WriteLine($"A határoló ív hossza: {Math.Round(ivK, 2)}");
        }
        static void Main(string[] args)
        {
            
        }
    }
}
