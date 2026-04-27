using Medarbejder_Pension_Oversigt_app_;
using System;

public class Medarbejder : IComparable<Medarbejder>, IEquatable<Medarbejder>
{
    public string ForNavn { get; set; }
    public string EfterNavn { get; set; }
    public DateTime Foedselsdato { get; set; }
    public Koen Koen { get; set; }
    public Afdeling Afdeling { get; set; }

    // Derived data (krav fra opgaven)
    public int Alder
    {
        get
        {
            int age = DateTime.Now.Year - Foedselsdato.Year;
            if (DateTime.Now.DayOfYear < Foedselsdato.DayOfYear)
                age--;
            return age;
        }
    }

    public string FuldtNavn => $"{ForNavn} {EfterNavn}";

    public Medarbejder(string forNavn, string efterNavn, DateTime foedselsdato, Koen koen, Afdeling afdeling)
    {
        ForNavn = forNavn;
        EfterNavn = efterNavn;
        Foedselsdato = foedselsdato;
        Koen = koen;
        Afdeling = afdeling;
    }

    public int CompareTo(Medarbejder other)
    {
        if (other == null) return 1;
        return EfterNavn.CompareTo(other.EfterNavn);
    }

    public bool Equals(Medarbejder other)
    {
        if (other == null) return false;

        return ForNavn == other.ForNavn &&
               EfterNavn == other.EfterNavn &&
               Foedselsdato == other.Foedselsdato;
    }
}