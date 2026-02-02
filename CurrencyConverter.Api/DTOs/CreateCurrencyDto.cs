namespace CurrencyConverter.Api.DTOs
{
    public class CreateCurrencyDto
    {
        public string Code { get; set; } //(USD, EUR, BTC, HURB)
        public string Name { get; set; }
        public bool IsCrypto { get; set; }
        public bool IsActive { get; set; }
    }
}
