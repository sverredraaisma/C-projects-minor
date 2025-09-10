namespace EnumOefening;

public readonly struct Valuta(MuntSoort muntSoort, decimal bedrag) : IEquatable<Valuta>
{
    public override bool Equals(object? obj)
    {
        return obj is Valuta other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine((int)MuntSoort, Bedrag);
    }

    public MuntSoort MuntSoort { get; } = muntSoort;
    public decimal Bedrag { get; } = bedrag;

    public override string ToString()
    {
        return $"{Bedrag:#.00} {MuntSoort.Code()}";
    }

    public Valuta ConvertTo(MuntSoort newMuntSoort)
    {
        if (MuntSoort == newMuntSoort) return this;

        var bedragInGulden = MuntSoort switch
        {
            MuntSoort.Euro => Bedrag * 2.20371M,
            MuntSoort.Dukaat => Bedrag * 5.1M,
            _ => Bedrag
        };

        var newBedrag = newMuntSoort switch
        {
            MuntSoort.Euro => bedragInGulden / 2.20371M,
            MuntSoort.Dukaat => bedragInGulden / 5.1M,
            _ => bedragInGulden
        };
        
        return new Valuta(newMuntSoort, newBedrag);
    }

    public static Valuta operator +(Valuta valuta, Valuta valuta2)
    {
        valuta2 = valuta2.ConvertTo(valuta.MuntSoort);
        return new Valuta(valuta.MuntSoort, valuta.Bedrag + valuta2.Bedrag);
    }

    public static Valuta operator *(Valuta valuta, decimal factor)
    {
        return new Valuta(valuta.MuntSoort, valuta.Bedrag * factor);
    }

    public bool Equals(Valuta other)
    {
        return Bedrag == other.ConvertTo(MuntSoort).Bedrag;
    }
    
    public static bool operator ==(Valuta valuta, Valuta valuta2)
    {
        return valuta.Equals(valuta2);
    }
    
    public static bool operator !=(Valuta valuta, Valuta valuta2)
    {
        return !valuta.Equals(valuta2);
    }
    
    public static implicit operator decimal(Valuta valuta)
    {
        return valuta.ConvertTo(MuntSoort.Euro).Bedrag;
    }

    public static implicit operator Valuta(decimal value)
    {
        return new Valuta(MuntSoort.Euro, value);
    }
}