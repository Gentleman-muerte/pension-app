using System;
using System.Collections.Generic;


        List<Medarbejder> medarbejdere = new List<Medarbejder>();

        // 10 medarbejdere
        medarbejdere.Add(new Medarbejder { ForNavn = "Anna", EfterNavn = "Jensen", Foedselsdato = new DateTime(1960, 1, 1), Koen = Medarbejder_Pension_Oversigt_app_.Koen.F });
        medarbejdere.Add(new Medarbejder { ForNavn = "Mette", EfterNavn = "Hansen", Foedselsdato = new DateTime(1990, 5, 5), Koen = Medarbejder_Pension_Oversigt_app_.Koen.F });
        medarbejdere.Add(new Medarbejder { ForNavn = "Lise", EfterNavn = "Olsen", Foedselsdato = new DateTime(1985, 3, 3), Koen = Medarbejder_Pension_Oversigt_app_.Koen.F });
        medarbejdere.Add(new Medarbejder { ForNavn = "Sara", EfterNavn = "Nielsen", Foedselsdato = new DateTime(1962, 7, 7), Koen = Medarbejder_Pension_Oversigt_app_.Koen.F });
        medarbejdere.Add(new Medarbejder { ForNavn = "Emma", EfterNavn = "Pedersen", Foedselsdato = new DateTime(2000, 8, 8), Koen = Medarbejder_Pension_Oversigt_app_.Koen.F });
        medarbejdere.Add(new Medarbejder { ForNavn = "Ida", EfterNavn = "Larsen", Foedselsdato = new DateTime(1995, 2, 2), Koen = Medarbejder_Pension_Oversigt_app_.Koen.F });

        medarbejdere.Add(new Medarbejder { ForNavn = "Peter", EfterNavn = "Madsen", Foedselsdato = new DateTime(1980, 4, 4), Koen = Medarbejder_Pension_Oversigt_app_.Koen.M });
        medarbejdere.Add(new Medarbejder { ForNavn = "Lars", EfterNavn = "Kristensen", Foedselsdato = new DateTime(1970, 6, 6), Koen = Medarbejder_Pension_Oversigt_app_.Koen.M });
        medarbejdere.Add(new Medarbejder { ForNavn = "Ole", EfterNavn = "Sørensen", Foedselsdato = new DateTime(1961, 9, 9), Koen = Medarbejder_Pension_Oversigt_app_.Koen.M });
        medarbejdere.Add(new Medarbejder { ForNavn = "Bo", EfterNavn = "Poulsen", Foedselsdato = new DateTime(1999, 10, 10), Koen = Medarbejder_Pension_Oversigt_app_.Koen.M });

        // Sorter efter efternavn
        medarbejdere.Sort();

        Console.WriteLine("Alle medarbejdere:");
        foreach (var m in medarbejdere)
        {
            Console.WriteLine($"{m.ForNavn} {m.EfterNavn}, {m.Alder()} år");
        }

        MedarbejderService service = new MedarbejderService();

        Console.WriteLine("\nKvinder:");
        foreach (var m in service.FiltrerKoen(medarbejdere, Medarbejder_Pension_Oversigt_app_.Koen.F))
        {
            Console.WriteLine($"{m.ForNavn} {m.EfterNavn}, {m.Alder}");
        }

        Console.WriteLine("\nMænd:");
        foreach (var m in service.FiltrerKoen(medarbejdere, Medarbejder_Pension_Oversigt_app_.Koen.M))
        {
            Console.WriteLine($"{m.ForNavn} {m.EfterNavn}, {m.Alder}");
        }

        Console.WriteLine("\nTæt på pension:");
        foreach (var m in service.FiltrerPension(medarbejdere))
        {
            Console.WriteLine($"{m.ForNavn} {m.EfterNavn}, {m.Alder}");
        }

        // Input
        Console.WriteLine("\nOpret ny medarbejder:");

        Console.Write("Fornavn: ");
        string fn = Console.ReadLine();

        Console.Write("Efternavn: ");
        string en = Console.ReadLine();

        Console.Write("Fødselsdato (yyyy-mm-dd): ");
        DateTime fd = DateTime.Parse(Console.ReadLine());

        Console.Write("Køn (M/F): ");
Medarbejder_Pension_Oversigt_app_.Koen k = (Medarbejder_Pension_Oversigt_app_.Koen)Enum.Parse(typeof(Medarbejder_Pension_Oversigt_app_.Koen), Console.ReadLine().ToUpper());

        Medarbejder ny = new Medarbejder
        {
            ForNavn = fn,
            EfterNavn = en,
            Foedselsdato = fd,
            Koen = k
        };

        bool findes = false;

        foreach (var m in medarbejdere)
        {
            if (m.Equals(ny))
            {
                findes = true;
                break;
            }
        }

        if (findes)
        {
            Console.WriteLine("Medarbejder findes allerede!");
        }
        else
        {
            medarbejdere.Add(ny);
            Console.WriteLine("Medarbejder tilføjet!");
        }

        Console.WriteLine("\nOpdateret liste:");
        medarbejdere.Sort();

foreach (var m in medarbejdere)
{
    Console.WriteLine($"{m.ForNavn} {m.EfterNavn}, {m.Alder()} år");
}