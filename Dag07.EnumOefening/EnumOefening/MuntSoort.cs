namespace EnumOefening;

public enum MuntSoort
{
    Gulden,
    Euro,
    Florijn,
    Dukaat,
}

public class Program
{
    public static void Main(string[] args)
    {
        
    }
    
    public static string GeldigInNederland(MuntSoort muntSoort)
    {
        return muntSoort switch
        {
            MuntSoort.Euro => "geldig",
            _ => "niet geldig"
        };
    }
}

public static class MuntSoortExtension
{
    public static string Code(this MuntSoort muntSoort)
    {
        return muntSoort switch
        {
            MuntSoort.Euro => "EUR",
            MuntSoort.Dukaat => "HD",
            MuntSoort.Gulden => "Hfl",
            MuntSoort.Florijn => "fl",
            _ => "???"
        };
    }

}

public static class StringExtension
{
    public static MuntSoort ToMuntSoort(this string s)
    {
        return s switch
        {
            "EUR" => MuntSoort.Euro,
            "HD" => MuntSoort.Dukaat,
            "Hfl" => MuntSoort.Gulden,
            "fl" => MuntSoort.Florijn,
            _ => throw new InvalidValutaException($"{s} is geen geldige valutacode")
        };
    }
}

public class InvalidValutaException(string message) : Exception(message);