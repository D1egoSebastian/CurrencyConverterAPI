namespace CurrencyConverter.Api.Models
{
    public class Exchangerate
    {
        public int Id { get; set; }
        public string FromCurrencyCode { get; set; }
        public string ToCurrencyCode { get; set;}
        public decimal Rate { get; set;}
        public DateTime UpdatedAt { get; set; }

    }
}
