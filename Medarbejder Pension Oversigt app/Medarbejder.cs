using Medarbejder_Pension_Oversigt_app_;
using System;

public class Medarbejder : IComparable<Medarbejder>, IEquatable<Medarbejder>
{
    public string ForNavn { get; set; }
    public string EfterNavn { get; set; }
    public DateTime Foedselsdato { get; set; }
    public Koen Koen { get; set; }

    public int Alder()
    {
        int alder = DateTime.Now.Year - Foedselsdato.Year;

        if (DateTime.Now.DayOfYear < Foedselsdato.DayOfYear)
        {
            alder--;
        }

        return alder;
    }

    public int CompareTo(Medarbejder other)
    {
        return this.EfterNavn.CompareTo(other.EfterNavn);
    }

    public bool Equals(Medarbejder other)
    {
        if (other == null) return false;

        return ForNavn == other.ForNavn &&
               EfterNavn == other.EfterNavn &&
               Foedselsdato == other.Foedselsdato &&
               Koen == other.Koen;
    }
}