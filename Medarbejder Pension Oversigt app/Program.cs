using Medarbejder_Pension_Oversigt_app_;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

var medarbejdere = new List<Medarbejder>()
{
    new Medarbejder("Jens", "Hansen", new DateTime(1960, 5, 1), Koen.Mand, Afdeling.SoftwareDevelopment),
    new Medarbejder("Anna", "Jensen", new DateTime(1970, 3, 12), Koen.Kvinde, Afdeling.Administration),
    new Medarbejder("Peter", "Larsen", new DateTime(1965, 8, 20), Koen.Mand, Afdeling.ServiceAndSupport)
};

var service = new MedarbejderService();

double[,] loenData =
{
    { 40000, 42000, 84000, 50000 },
    { 30000, 32000, 64000, 37500 },
    { 28000, 30000, 60000, 35000 }
};

bool running = true;

while (running)
{
    Console.Clear();

    Console.WriteLine("1. Vis alle medarbejdere");
    Console.WriteLine("2. Vis kvinder");
    Console.WriteLine("3. Vis mænd");
    Console.WriteLine("4. Vis pension (<= 5 år)");
    Console.WriteLine("5. Registrer ny medarbejder");
    Console.WriteLine("6. Vis jagged array demo");
    Console.WriteLine("7. Afslut");

    Console.Write("Vælg: ");
    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            foreach (var m in medarbejdere)
                PrintMedarbejder(m);
            break;

        case "2":
            PrintListe(service.FiltrerKoen(medarbejdere, Koen.Kvinde));
            break;

        case "3":
            PrintListe(service.FiltrerKoen(medarbejdere, Koen.Mand));
            break;

        case "4":
            var pensionListe = service.FiltrerPension(medarbejdere);

            foreach (var r in pensionListe)
            {
                var original = medarbejdere.First(m => m.FuldtNavn == r.FuldtNavn);
                double bonus = service.GetPensionBonus(original, loenData);

                Console.WriteLine($"{r.FuldtNavn} - Alder: {r.Alder} - Bonus: {bonus}");
            }
            break;

        case "5":
            OpretMedarbejder(medarbejdere);
            break;

        case "6":
            JaggedArrayDemo();
            break;

        case "7":
            running = false;
            break;

        default:
            Console.WriteLine("Ugyldigt valg");
            break;
    }

    Console.WriteLine("\nTryk en tast...");
    Console.ReadKey();
}

static void PrintListe(List<MedarbejderRecord> liste)
{
    foreach (var m in liste)
        Console.WriteLine($"{m.FuldtNavn} - Alder: {m.Alder}");
}

static void PrintMedarbejder(Medarbejder m)
{
    Console.WriteLine($"{m.FuldtNavn} - {FormatEnum(m.Koen)} - {FormatEnum(m.Afdeling)} - Alder: {m.Alder()}");
}

static void OpretMedarbejder(List<Medarbejder> liste)
{
    Console.Write("Fornavn: ");
    string fn = Console.ReadLine();

    Console.Write("Efternavn: ");
    string en = Console.ReadLine();

    Console.Write("Fødselsdato (yyyy-mm-dd): ");
    DateTime fd = DateTime.Parse(Console.ReadLine());

    Console.WriteLine("Vælg køn:");
    foreach (var v in Enum.GetValues(typeof(Koen)))
        Console.WriteLine($"{(int)v} - {FormatEnum((Enum)v)}");

    Koen koen = (Koen)int.Parse(Console.ReadLine());

    Console.WriteLine("Vælg afdeling:");
    foreach (var v in Enum.GetValues(typeof(Afdeling)))
        Console.WriteLine($"{(int)v} - {FormatEnum((Enum)v)}");

    Afdeling afd = (Afdeling)int.Parse(Console.ReadLine());

    liste.Add(new Medarbejder(fn, en, fd, koen, afd));
}

static void JaggedArrayDemo()
{
    string[][] teams =
    {
        new string[] { "Dev1", "Dev2" },
        new string[] { "Admin1" },
        new string[] { "Support1", "Support2" }
    };

    for (int i = 0; i < teams.Length; i++)
    {
        for (int j = 0; j < teams[i].Length; j++)
        {
            Console.WriteLine(teams[i][j]);
        }
    }
}

static string FormatEnum(Enum value)
{
    return Regex.Replace(value.ToString(), "(\\B[A-Z])", " $1");
}