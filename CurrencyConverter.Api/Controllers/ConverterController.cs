using CurrencyConverter.Api.Data;
using CurrencyConverter.Api.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverter.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConverterController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ConverterController(AppDbContext context)
        {
            _context = context; 
        }

        [HttpGet]
        public IActionResult Get(string from, string to, decimal amount)
        {
            if (amount <= 0)
            {
                return BadRequest("Must be a valid amount.");
            }

            var fromCurrency = _context.Currency.FirstOrDefault(f => f.Code == from);
            var toCurrency = _context.Currency.FirstOrDefault(t => t.Code == to);

            if (fromCurrency == null || toCurrency == null)
            {
                return NotFound("Currency not found.");
            }

            var exchangeRate = _context.Exchangerate.FirstOrDefault(x =>
                x.FromCurrencyCode == fromCurrency.Code &&
                x.ToCurrencyCode == toCurrency.Code
            );

            if (exchangeRate == null)
            {
                return NotFound("Rate not available to convert.");
            }

            var resultAmount = amount * exchangeRate.Rate;

            var response = new ConvertResponseDto
            {
                From = from,
                To = to,
                OriginalAmount = amount,
                Rate = exchangeRate.Rate,
                ConvertedAmount = resultAmount,
                UpdatedAt = exchangeRate.UpdatedAt
            };

            return Ok(response);
        }

    }
}
