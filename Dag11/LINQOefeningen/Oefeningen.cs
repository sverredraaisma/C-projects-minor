namespace LINQOefeningen;

public class Oefeningen
{
    public static int AantalVerschillendeNamen(List<string> namen) =>
        namen.Distinct().Count();

    private static IEnumerable<string> AlleNamenMetLetterMethod(List<string> namen, string letter) => 
        namen.Where(n => n.Contains(letter, StringComparison.CurrentCultureIgnoreCase));
    
    public static int AantalNamenMetLetterMethod(List<string> namen, string letter) =>
        AlleNamenMetLetterMethod(namen, letter).Count();
    
    public static int AantalNamenMetLetterComprehension(List<string> namen, string letter) =>
        (
            from n in namen 
            where n.Contains(letter, StringComparison.CurrentCultureIgnoreCase) 
            select n
        ).Count();

    public static IEnumerable<char> EersteLettersNaamMetLetterMethod(List<string> namen, string letter) =>
        AlleNamenMetLetterMethod(namen, letter).Select(n => n[0]).OrderByDescending(c => c);
    
    public static IEnumerable<char> EersteLettersNaamMetLetterComprehension(List<string> namen, string letter) =>
        from n in namen 
        where n.Contains(letter, StringComparison.CurrentCultureIgnoreCase)
        orderby n[0] descending
        select n[0];

    public static int SomLengtesKortsteNamenMethod(List<string> namen)
    {
        if (namen.Count == 0) return 0;
        var kortsteLengte = namen.Min(n => n.Length);
        return namen.Where(n => n.Length == kortsteLengte).Sum(n => n.Length);
    }

    public static int SomLengtesKortsteNamenComprehension(List<string> namen)
    {
        if (namen.Count == 0) return 0;
        var kortsteLengte = (
            from n in namen
            select n.Length
        ).Min();
        
        return (
            from n in namen
            where n.Length == kortsteLengte 
            select n.Length
        ).Sum();
    }

    public static IEnumerable<string> AlleNamenMetDeMeestVoorkomendeLengteMethod(List<string> namen)
    {
        if (namen.Count == 0) return new List<string>();
        return namen.GroupBy(n => n.Length).OrderByDescending(g => g.Count()).First();
    }

    public static IEnumerable<string> AlleNamenMetDeMeestVoorkomendeLengteComprehension(List<string> namen)
    {
        if (namen.Count == 0) return new List<string>();
        return (
            from n in namen
            group n by n.Length
            into g
            orderby g.Count() descending
            select g
        ).First();
    }
}