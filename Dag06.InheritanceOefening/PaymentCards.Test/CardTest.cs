namespace PaymentCards.Test;

public class CardTest
{
    
    [Fact]
    public void CardInitializedWithCorrectBalance()
    {
        Card card = new NormalPaymentCard(100);
        
        var balance = card.Balance;
        
        Assert.Equal(100, balance);
    }

    [Fact]
    public void CardCanPay()
    {
        Card card = new NormalPaymentCard(100);
        
        card.Pay(50);
        var balance = card.Balance;
        
        Assert.Equal(50, balance);
    }
    
    [Fact]
    public void CardThrowsExceptionWhenPayingMoreThanBalance()
    {
        Card card = new NormalPaymentCard(100);
        
        var thrownException = Assert.Throws<SaldoOntoereikendException>(() => card.Pay(101));
        
        Assert.Equal("Uw saldo van 100 Euro is ontoereikend om een bedrag van 101 mee te betalen", thrownException.Message);
    }
    
    [Fact]
    public void VipCardHasDefaultDiscountOf10Percent()
    {
        var card = new VipCard(100);
        
        var discount = card.Discount;
        
        Assert.Equal(0.1, discount);
    }
    
    [Fact]
    public void VipCardCanPay()
    {
        var card = new VipCard(100, 0);
        
        card.Pay(50);
        var balance = card.Balance;
        
        Assert.Equal(50, balance);
    }
    
    [Fact]
    public void VipCardCanPayWithDiscount()
    {
        var card = new VipCard(100, 0.5);
        
        card.Pay(50);
        var balance = card.Balance;
        
        Assert.Equal(75, balance);
    }
    
    [Fact]
    public void VipCardCanGoNegative()
    {
        var card = new VipCard(100, 0);
        
        card.Pay(150);
        var balance = card.Balance;
        
        Assert.Equal(-50, balance);
    }
}