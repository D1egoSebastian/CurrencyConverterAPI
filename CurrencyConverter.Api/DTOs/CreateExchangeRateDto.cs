namespace CurrencyConverter.Api.DTOs
{
    public class CreateExchangeRateDto
    {
        public string FromCurrencyCode { get; set; }
        public string ToCurrencyCode { get; set; }
        public decimal Rate { get; set; }
    }
}
