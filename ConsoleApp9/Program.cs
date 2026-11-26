Auto? nowySamochod = null;

bool dziala = true;

while (dziala)
{
    Console.WriteLine("\nWybierz opcję:");
    Console.WriteLine("1. Dodaj Auto");
    Console.WriteLine("2. Wybierz Działanie");
    Console.WriteLine("3. Zakończ program");

    switch (Console.ReadLine())
    {
        case "1":
            Console.WriteLine("Wprowadź dane samochodu:");
            Console.Write("Cena: ");
            double cena = Convert.ToDouble(Console.ReadLine());
            Console.Write("Model: ");
            string model = Console.ReadLine();
            Console.Write("Marka: ");
            string marka = Console.ReadLine();
            Console.Write("Przebieg: ");
            int przebieg = Convert.ToInt32(Console.ReadLine());
            Console.Write("Rocznik: ");
            int rocznik = Convert.ToInt32(Console.ReadLine());
            nowySamochod = new Auto(cena, model, marka, przebieg, rocznik);
            Console.WriteLine("Samochód został dodany. Teraz możesz wybrać działanie.");
            break;
        case "2":
            if (nowySamochod is null)
            {
                Console.WriteLine("Najpierw dodaj samochód.");
                break;
            }

            Console.WriteLine("Wybierz działanie:");
            Console.WriteLine("1. Prowadź");
            Console.WriteLine("2. Zatrzymaj");
            Console.WriteLine("3. Opisz");
            Console.WriteLine("4. Promocja");
            switch (Console.ReadLine())
            {
                case "1":
                    nowySamochod.Prowadz();
                    break;
                case "2":
                    nowySamochod.Zatrzymaj();
                    break;
                case "3":
                    nowySamochod.Opisz();
                    break;
                case "4":
                    Console.Write("Podaj procent promocji: ");
                    double procent = Convert.ToDouble(Console.ReadLine());
                    nowySamochod.Promocja(procent);
                    break;
                default:
                    Console.WriteLine("Nieprawidłowa opcja.");
                    break;
            }
            break;
        default:
            Console.WriteLine("Nieprawidłowa opcja.");
            break;
    }
}

