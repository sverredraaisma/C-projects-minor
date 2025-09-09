namespace PaymentCards;

internal class VipCard(double balance, double discount = 0.1) : Card(balance)
{
    public double Discount { get; } = discount;
    
    public override void Pay(double amount)
    {
        var discountedAmount = amount - amount * Discount;
        
        Balance -= discountedAmount;
    }
}