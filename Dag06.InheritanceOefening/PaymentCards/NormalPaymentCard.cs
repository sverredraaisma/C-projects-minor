namespace PaymentCards;

internal class NormalPaymentCard(double balance) : Card(balance)
{
    public override void Pay(double amount)
    {
        if (Balance < amount)
        {
            throw new SaldoOntoereikendException("Uw saldo van " + Balance + " Euro is ontoereikend om een bedrag van " + amount + " mee te betalen");
        }
        
        Balance -= amount;
    }
}

internal class SaldoOntoereikendException(string message) : Exception(message);