namespace PaymentCards;

internal abstract class Card(double balance)
{
    public double Balance { get; protected set; } = balance;

    public abstract void Pay(double amount);
    
}