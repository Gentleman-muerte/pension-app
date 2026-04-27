using Medarbejder_Pension_Oversigt_app_;
using System;
using System.Collections.Generic;
using System.Linq;

var medarbejdere = new List<Medarbejder>
{
    // Software Development
    new Medarbejder("Anna", "Jensen", new DateTime(1960, 5, 12), Koen.Kvinde, Afdeling.SoftwareDevelopment),
    new Medarbejder("Lars", "Kristensen", new DateTime(1962, 4, 10), Koen.Mand, Afdeling.SoftwareDevelopment),
    new Medarbejder("Mette", "Hansen", new DateTime(1988, 9, 21), Koen.Kvinde, Afdeling.SoftwareDevelopment),

    // Administration
    new Medarbejder("Peter", "Madsen", new DateTime(1958, 9, 15), Koen.Mand, Afdeling.Administration),
    new Medarbejder("Sara", "Nielsen", new DateTime(1975, 3, 5), Koen.Kvinde, Afdeling.Administration),
    new Medarbejder("Bo", "Poulsen", new DateTime(1966, 12, 30), Koen.Mand, Afdeling.Administration),

    // Service & Support
    new Medarbejder("Ole", "Sørensen", new DateTime(1970, 1, 25), Koen.Mand, Afdeling.ServiceAndSupport),
    new Medarbejder("Ida", "Pedersen", new DateTime(1995, 2, 14), Koen.Kvinde, Afdeling.ServiceAndSupport),
    new Medarbejder("Emil", "Andersen", new DateTime(1990, 6, 5), Koen.Mand, Afdeling.ServiceAndSupport)
};

// 3D ARRAY: [Afdeling, Koen, Loentype]
// 0 = salary, 1 = bonus
double[,,] loenData =
{
    {
        { 40000, 50000 },
        { 42000, 84000 }
    },
    {
        { 30000, 37500 },
        { 32000, 64000 }
    },
    {
        { 28000, 35000 },
        { 30000, 60000 }
    }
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
    Console.WriteLine("6. Opdater løn matrix");
    Console.WriteLine("7. Afslut");

    Console.Write("\nVælg: ");
    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            foreach (var m in medarbejdere)
                Print(m, loenData);
            break;

        case "2":
            PrintList(medarbejdere.Where(m => m.Koen == Koen.Kvinde).ToList(), loenData);
            break;

        case "3":
            PrintList(medarbejdere.Where(m => m.Koen == Koen.Mand).ToList(), loenData);
            break;

        case "4":
            var pension = medarbejdere.Where(m => m.Alder >= 62).ToList();

            foreach (var m in pension)
            {
                int afd = (int)m.Afdeling;
                int koen = (int)m.Koen;

                double bonus = loenData[afd, koen, 1];

                Console.WriteLine($"{m.FuldtNavn} - Alder: {m.Alder} - Bonus: {bonus}");
            }
            break;

        case "5":
            CreateEmployee(medarbejdere);
            break;

        case "6":
            UpdateSalaryMatrix(loenData);
            break;

        case "7":
            running = false;
            break;
    }

    Console.WriteLine("\nTryk en tast...");
    Console.ReadKey();
}

// ---------------- METHODS ----------------

static void Print(Medarbejder m, double[,,] loenData)
{
    int afd = (int)m.Afdeling;
    int koen = (int)m.Koen;

    double bonus = loenData[afd, koen, 1];

    Console.WriteLine($"{m.FuldtNavn} | {m.Alder} år | {m.Koen} | {m.Afdeling} | Bonus: {bonus}");
}

static void PrintList(List<Medarbejder> list, double[,,] loenData)
{
    foreach (var m in list)
        Print(m, loenData);
}

static void CreateEmployee(List<Medarbejder> list)
{
    Console.Write("Fornavn: ");
    string fn = Console.ReadLine();

    Console.Write("Efternavn: ");
    string en = Console.ReadLine();

    Console.Write("Fødselsdato (yyyy-mm-dd): ");
    DateTime fd = DateTime.Parse(Console.ReadLine());

    Console.WriteLine("Køn:");
    foreach (var v in Enum.GetValues(typeof(Koen)))
        Console.WriteLine($"{(int)v} - {v}");
    Koen koen = (Koen)int.Parse(Console.ReadLine());

    Console.WriteLine("Afdeling:");
    foreach (var v in Enum.GetValues(typeof(Afdeling)))
        Console.WriteLine($"{(int)v} - {v}");
    Afdeling afd = (Afdeling)int.Parse(Console.ReadLine());

    list.Add(new Medarbejder(fn, en, fd, koen, afd));
}

static void UpdateSalaryMatrix(double[,,] data)
{
    Console.WriteLine("Vælg afdeling:");
    foreach (var v in Enum.GetValues(typeof(Afdeling)))
        Console.WriteLine($"{(int)v} - {v}");
    int afd = int.Parse(Console.ReadLine());

    Console.WriteLine("Vælg køn:");
    foreach (var v in Enum.GetValues(typeof(Koen)))
        Console.WriteLine($"{(int)v} - {v}");
    int koen = int.Parse(Console.ReadLine());

    Console.Write("Ny gennemsnitsløn: ");
    double salary = double.Parse(Console.ReadLine());

    data[afd, koen, 0] = salary;

    // auto bonus update
    if (koen == 0)
        data[afd, koen, 1] = salary * 1.25;
    else
        data[afd, koen, 1] = salary * 2;

    Console.WriteLine("Løn opdateret!");
}