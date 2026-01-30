namespace CurrencyConverter.Api.DTOs
{
    public class ConvertRequestDto
    {
        public string From { get; set; } = null!;
        public string To { get; set; } = null!;
        public decimal Amount { get; set; }
    }
}
