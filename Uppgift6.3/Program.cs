using System;

class Program
{
    static void Main()
    {
        bool b1 = true;

        while (b1)
        {
            Console.WriteLine("\n--- MENY ---");
            Console.WriteLine("1. Addera tre tal");
            Console.WriteLine("2. Största talet av två tal");
            Console.WriteLine("3. Avsluta programmet");
            Console.Write("Välj ett alternativ: ");

            string val = Console.ReadLine();

            switch (val)
            {
                case "1":
                    MenyvalAddera();
                    break;

                case "2":
                    MenyvalStörstaTalet();
                    break;

                case "3":
                    b1 = false;
                    Console.WriteLine("Programmet avslutas.");
                    break;

                default:
                    Console.WriteLine("Ogiltigt val, försök igen.");
                    break;
            }
        }
    }

    // ===== Meny-metoder =====
    static void MenyvalAddera()
    {
        Console.Write("Ange tal 1: ");
        int t1 = int.Parse(Console.ReadLine());

        Console.Write("Ange tal 2: ");
        int t2 = int.Parse(Console.ReadLine());

        Console.Write("Ange tal 3: ");
        int t3 = int.Parse(Console.ReadLine());

        int summa = Addera(t1, t2, t3);
        Console.WriteLine($"Summan är: {summa}");
    }

    static void MenyvalStörstaTalet()
    {
        Console.Write("Ange tal 1: ");
        int t4 = int.Parse(Console.ReadLine());

        Console.Write("Ange tal 2: ");
        int t5 = int.Parse(Console.ReadLine());

        int största = Störst(t4, t5);
        Console.WriteLine($"Det största talet är: {största}");
    }

    // ===== Tidigare metoder =====
    static int Addera(int a, int b, int c)
    {
        return a + b + c;
    }

    static int Störst(int a, int b)
    {
        return a > b ? a : b;
    }
}

