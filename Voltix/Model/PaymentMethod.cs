namespace Voltix.Model
{
    public enum PaymentMethod
    {
        CashToCollector = 1,
        WhishMoney = 2,     
        OMT = 3,             
        PayPal = 4,
        Stripe = 5          // Checkout online
    }

    public static class PaymentMethodExtensions
    {
        public static string Label(this PaymentMethod method) => method switch
        {
            PaymentMethod.CashToCollector => "Cash",
            PaymentMethod.WhishMoney => "Whish Money",
            PaymentMethod.OMT => "OMT",
            PaymentMethod.PayPal => "PayPal",
            PaymentMethod.Stripe => "Online (Stripe)",
            _ => method.ToString()
        };
    }
}
