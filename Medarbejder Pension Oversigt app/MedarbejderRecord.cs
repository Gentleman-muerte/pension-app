public class MedarbejderRecord
{
    public string FuldtNavn { get; set; }
    public int Alder { get; set; }

    public MedarbejderRecord(string navn, int alder)
    {
        FuldtNavn = navn;
        Alder = alder;
    }
}