using Medarbejder_Pension_Oversigt_app_;
using System.Collections.Generic;
using System.Linq;

public class MedarbejderService
{
    public List<MedarbejderRecord> FiltrerKoen(List<Medarbejder> liste, Koen koen)
    {
        return liste
            .Where(m => m.Koen == koen)
            .Select(m => new MedarbejderRecord(m.ForNavn, m.EfterNavn, m.Alder()))
            .ToList();
    }

    public List<MedarbejderRecord> FiltrerPension(List<Medarbejder> liste)
    {
        int pensionsAlder = 67;

        return liste
            .Where(m => pensionsAlder - m.Alder() <= 5)
            .Select(m => new MedarbejderRecord(m.ForNavn, m.EfterNavn, m.Alder()))
            .ToList();
    }
}