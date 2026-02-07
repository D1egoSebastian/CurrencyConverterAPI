using CurrencyConverter.Api.Data;
using CurrencyConverter.Api.DTOs;
using CurrencyConverter.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CurrencyConverter.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExchangeRatesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ExchangeRatesController(AppDbContext context)
        {
            _context = context;
        }


        [HttpPost]
        public IActionResult AddRate([FromBody] CreateExchangeRateDto dto)
        {
            try
            {

                if (dto.Rate <= 0)
                {
                    return BadRequest("Rate must be greater than zero.");
                }

                var fromExists = _context.Currency.Any(x => x.Code == dto.FromCurrencyCode && x.IsActive);
                var toExists = _context.Currency.Any(x => x.Code == dto.ToCurrencyCode && x.IsActive);

                if (!fromExists || !toExists)
                    return BadRequest("Invalid currency code.");

                var existrate = _context.Exchangerate.Any(
                        x => x.FromCurrencyCode == dto.FromCurrencyCode &&
                        x.ToCurrencyCode == dto.ToCurrencyCode
                    );

                if (existrate == true)
                {
                    return Conflict("Exchange rate already exists.");

                }


                var newExchangerate = new Exchangerate
                {
                    FromCurrencyCode = dto.FromCurrencyCode,
                    ToCurrencyCode = dto.ToCurrencyCode,
                    Rate = dto.Rate,
                    UpdatedAt = DateTime.UtcNow
                };

                

                _context.Exchangerate.Add(newExchangerate);
                _context.SaveChanges();

                return CreatedAtAction(
                    nameof(GetRatesById),
                    new { id = newExchangerate.Id },
                    newExchangerate
                );

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }


        }

        [HttpGet]
        public IActionResult GetRates()
        {
            var exchangeRate = _context.Exchangerate.ToList();

            if (!exchangeRate.Any())
            {
                return NoContent();
            }

            return Ok(exchangeRate);
        }

        [HttpGet("{id}")]
        public IActionResult GetRatesById(int id)
        {
            var ExistingExchangerate = _context.Exchangerate.FirstOrDefault(x => x.Id == id);

            if (ExistingExchangerate == null)
            {
                return NotFound();

            }

            return Ok(ExistingExchangerate);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateRate(int id, CreateExchangeRateDto dto)
        {

            if (dto.Rate <= 0)
            {
                return BadRequest("Rate must be greater than zero.");
            }

            var ExistingExchangerate = _context.Exchangerate.FirstOrDefault(x => x.Id == id);

            if (ExistingExchangerate == null)
            {
                return NotFound("Exchange rate not found.");
            }



            ExistingExchangerate.FromCurrencyCode = dto.FromCurrencyCode;
            ExistingExchangerate.ToCurrencyCode = dto.ToCurrencyCode;
            ExistingExchangerate.Rate = dto.Rate;
            ExistingExchangerate.UpdatedAt = DateTime.UtcNow;



            _context.SaveChanges();
            return Ok(ExistingExchangerate);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteRate(int id)
        {
            var ExistingExchangerate = _context.Exchangerate.FirstOrDefault(x => x.Id == id);

            if (ExistingExchangerate == null)
            {
                return NotFound();

            }

            _context.Exchangerate.Remove(ExistingExchangerate);
            _context.SaveChanges();
            return Ok();
        }

    }
}
