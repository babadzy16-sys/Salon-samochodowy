public class Samochody
{
    private static double cena;
    private static string model = string.Empty;
    private static string marka = string.Empty;
    private static int przebieg;
    private static int rocznik;
    private static bool autoDodane;

    public static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n1. Dodaj Auto\n2. Wybierz Działanie\n3. Zakończ");
            switch (Console.ReadLine())
            {
                case "1":
                    DodajAuto();
                    break;

                case "2":
                    if (!autoDodane)
                    {
                        Console.WriteLine("Najpierw dodaj samochód.");
                        break;
                    }

                    Console.WriteLine("1. Prowadź\n2. Zatrzymaj\n3. Opisz\n4. Promocja");
                    switch (Console.ReadLine())
                    {
                        case "1":
                            Prowadz();
                            break;
                        case "2":
                            Zatrzymaj();
                            break;
                        case "3":
                            Opisz();
                            break;
                        case "4":
                            Promocja(Liczba("Procent promocji: "));
                            break;
                        default:
                            Console.WriteLine("Nieprawidłowa opcja.");
                            break;
                    }
                    break;

                case "3":
                    Console.WriteLine("Zamykanie programu.");
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Nieprawidłowa opcja.");
                    break;
            }
        }
    }

    private static void DodajAuto()
    {
        cena = Liczba("Cena: ");
        model = Tekst("Model: ");
        marka = Tekst("Marka: ");
        przebieg = LiczbaInt("Przebieg: ");
        rocznik = LiczbaInt("Rocznik: ");
        autoDodane = true;
        Console.WriteLine("Samochód został dodany.");
    }

    private static void Prowadz()
    {
        przebieg += 100;
        Console.WriteLine("Samochód jest w ruchu.");
    }

    private static void Zatrzymaj()
    {
        Console.WriteLine("Przebieg stanowi {0} km.", przebieg);
    }

    private static void Opisz()
    {
        Console.WriteLine("Marka: {0}, Model: {1}, Rocznik: {2}, Przebieg: {3} km, Cena: {4} zł", marka, model, rocznik, przebieg, cena);
    }

    private static void Promocja(double procent)
    {
        cena -= cena * (procent / 100);
        Console.WriteLine("Nowa cena na Black Friday: {0} zł", cena);
    }

    private static double Liczba(string tekst)
    {
        Console.Write(tekst);
        double wynik;
        while (!double.TryParse(Console.ReadLine(), out wynik))
        {
            Console.Write("Niepoprawna liczba. Spróbuj ponownie: ");
        }
        return wynik;
    }

    private static int LiczbaInt(string tekst)
    {
        Console.Write(tekst);
        int wynik;
        while (!int.TryParse(Console.ReadLine(), out wynik))
        {
            Console.Write("Niepoprawna liczba. Spróbuj ponownie: ");
        }
        return wynik;
    }

    private static string Tekst(string tekst)
    {
        Console.Write(tekst);
        return Console.ReadLine() ?? string.Empty;
    }
}
