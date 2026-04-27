using Medarbejder_Pension_Oversigt_app_;
using System;

public class Medarbejder : IComparable<Medarbejder>, IEquatable<Medarbejder>
{
    public string ForNavn { get; set; }
    public string EfterNavn { get; set; }
    public DateTime Foedselsdato { get; set; }
    public Koen Koen { get; set; }
    public Afdeling Afdeling { get; set; }

    public Medarbejder(string forNavn, string efterNavn, DateTime foedselsdato, Koen koen, Afdeling afdeling)
    {
        ForNavn = forNavn;
        EfterNavn = efterNavn;
        Foedselsdato = foedselsdato;
        Koen = koen;
        Afdeling = afdeling;
    }

    public int Alder()
    {
        int alder = DateTime.Now.Year - Foedselsdato.Year;
        if (DateTime.Now.DayOfYear < Foedselsdato.DayOfYear)
            alder--;
        return alder;
    }

    public string FuldtNavn => $"{ForNavn} {EfterNavn}";

    public int CompareTo(Medarbejder other)
    {
        if (other == null) return 1;
        return EfterNavn.CompareTo(other.EfterNavn);
    }

    public bool Equals(Medarbejder other)
    {
        if (other == null) return false;

        return string.Equals(ForNavn, other.ForNavn, StringComparison.OrdinalIgnoreCase) &&
               string.Equals(EfterNavn, other.EfterNavn, StringComparison.OrdinalIgnoreCase) &&
               Foedselsdato == other.Foedselsdato;
    }
}