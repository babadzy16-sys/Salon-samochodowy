// Aplikacja salon samochodów.
// Właściwości: cena, model, marka, przebieg, rocznik.
// Metody: Prowadz(), Zatrzymaj(), Opisz(), Promocja().
// Menu i formularz dodawania nowego samochodu znajdują się w Program.cs.
public class Auto
{
    private double Cena;
    private string Model;
    private string Marka;
    private int Przebieg;
    private int Rocznik;
    public Auto(double cena, string model, string marka, int przebieg, int rocznik)
    {
       Cena = cena;
       Model = model;
       Marka = marka;
       Przebieg = przebieg;
       Rocznik = rocznik;
    }
    public void Prowadz()
    {
        Przebieg += 100;
        Console.WriteLine("Samochód jest w ruchu.");
    }
    public void Zatrzymaj()
    {
        Console.WriteLine("Przebieg stanowi {0} km.", Przebieg);
    }
    public void Opisz()
    {
        Console.WriteLine("Marka: {0}, Model: {1}, Rocznik: {2}, Przebieg: {3} km, Cena: {4} zł", Marka, Model, Rocznik, Przebieg, Cena);
    }
    public
    void Promocja(double procent)
    {
        Cena -= Cena * 0.1;
        Console.WriteLine("Nowa cena na Black Friday: {0} zł", Cena);
    }
  
}




