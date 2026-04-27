using Medarbejder_Pension_Oversigt_app_;
using System.Collections.Generic;
using System.Linq;

public class MedarbejderService
{
    private const int PENSIONS_ALDER = 67;

    public List<MedarbejderRecord> FiltrerKoen(List<Medarbejder> liste, Koen koen)
    {
        return liste
            .Where(m => m.Koen == koen)
            .Select(m => new MedarbejderRecord(m.FuldtNavn, m.Alder()))
            .ToList();
    }

    public List<MedarbejderRecord> FiltrerPension(List<Medarbejder> liste)
    {
        return liste
            .Where(m => m.Alder() >= PENSIONS_ALDER - 5)
            .Select(m => new MedarbejderRecord(m.FuldtNavn, m.Alder()))
            .ToList();
    }

    public double GetPensionBonus(Medarbejder m, double[,] loenData)
    {
        int afdelingIndex = (int)m.Afdeling;

        if (m.Koen == Koen.Mand)
            return loenData[afdelingIndex, 2];

        return loenData[afdelingIndex, 3];
    }
}