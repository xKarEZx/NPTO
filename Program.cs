using System;

class Wizytowka
{
    public string imie;
    public string nazwisko;
    public string stanowisko;
    public string firma;
    public string email;
    public string urmom;
    public int? telefon;

    public Wizytowka(string imie, string nazwisko, string stanowisko = "", string firma = "", string email = "", int? telefon = null)
    {
        this.imie = imie;
        this.nazwisko = nazwisko;
        this.stanowisko = stanowisko;
        this.firma = firma;
        this.email = email;
        this.telefon = telefon;
    }

    public void PokazSkrocona()
    {
        Console.Write(imie + " " + nazwisko);

        if (!string.IsNullOrEmpty(stanowisko) || !string.IsNullOrEmpty(firma))
        {
            Console.Write(" (");

            if (!string.IsNullOrEmpty(stanowisko))
                Console.Write(stanowisko);

            if (!string.IsNullOrEmpty(stanowisko) && !string.IsNullOrEmpty(firma))
                Console.Write(" at ");

            if (!string.IsNullOrEmpty(firma))
                Console.Write(firma);

            Console.Write(")");
        }

        Console.WriteLine();
    }

    public void PokazPelna()
    {
        if (!string.IsNullOrEmpty(imie))
        {
            Console.WriteLine("============================");
            Console.WriteLine(imie + " " + nazwisko);
        }
        if (!string.IsNullOrEmpty(stanowisko))
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine(stanowisko);
        }

        if (!string.IsNullOrEmpty(firma))
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine(firma);
        }

        if (!string.IsNullOrEmpty(email) || telefon.HasValue)
            Console.WriteLine("----------------------------");

        if (!string.IsNullOrEmpty(email))
            Console.WriteLine("E-mail: " + email);

        if (telefon.HasValue)
            Console.WriteLine("Telefon: " + telefon.Value);

        Console.WriteLine("============================");
    }
}


class Program
{
    static void Main()
    {
        Wizytowka osoba4 = new Wizytowka(
           "Maciej",
           "Karabowicz",
           "",
           "",
           ""



            );
        Wizytowka osoba1 = new Wizytowka(
            "Jan",
            "Kowalski",
            "Senior Developer",
            "TechCorp Solutions",
            "jan.kowalski@gmail.com",
            123456789
        );

        Wizytowka osoba2 = new Wizytowka(
            "Anna",
            "Lis",
            "Manager",
            "",
            "anna.lis@gmail.com"
        );

        Wizytowka osoba3 = new Wizytowka(
            "Piotr",
            "Nowak",
            "",
            "",
            "",
            555222111
        );

        Console.WriteLine("Skrócona wizytówka dla osoby z pełnymi danymi:");
        osoba1.PokazSkrocona();

        Console.WriteLine();

        Console.WriteLine("Pełna wizytówka dla osoby z niepełnymi danymi:");
        osoba2.PokazPelna();

        Console.WriteLine();

        Console.WriteLine("Pozostałe wizytówki:");
        osoba1.PokazPelna();
        osoba3.PokazPelna();

        Console.WriteLine("Dodatkowa:");
        osoba4.PokazPelna();
    }
}