namespace CurrencyConverter.Api.DTOs
{
    public class ConvertResponseDto
    {
        public string From { get; set; } = null!;
        public string To { get; set; } = null!;
        public decimal OriginalAmount { get; set; }
        public decimal Rate { get; set; }
        public decimal ConvertedAmount { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
