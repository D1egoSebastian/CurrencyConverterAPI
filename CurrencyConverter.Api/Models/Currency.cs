namespace CurrencyConverter.Api.Models
{
    public class Currency
    {
        public int Id { get; set; }
        public string Code { get; set; } //(USD, EUR, BTC, HURB)
        public string Name { get; set; }
        public bool IsCrypto { get; set; }
        public bool IsActive { get; set; }
    }
}
