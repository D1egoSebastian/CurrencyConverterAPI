using CurrencyConverter.Api.Data;
using CurrencyConverter.Api.DTOs;
using CurrencyConverter.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CurrencyConverter.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrenciesController : ControllerBase
    {

        private readonly AppDbContext _context;

        public CurrenciesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetCurrencies()
        {
            var currencies = _context.Currency.ToList();

            return Ok(currencies);
        }

        [HttpGet("{code}")]
        public IActionResult GetCurrenciesCode(string code)
        {
            var currencycode = _context.Currency.FirstOrDefault(x => x.Code == code);

            if (currencycode == null)
            {
                return BadRequest("Not found");
            }

            return Ok(currencycode);
        }

        [HttpPost]
        public IActionResult AddCurrency([FromBody] CreateCurrencyDto dto)
        {
            try
            {
                var CurrencyNew = new Currency
                {
                    Code = dto.Code,
                    Name = dto.Name,
                    IsCrypto = dto.IsCrypto,
                    IsActive = dto.IsActive
                };

                var exists = _context.Currency.Any(x =>  x.Code == CurrencyNew.Code);

                if(exists)
                {
                    return BadRequest("currency already exist!");
                }

                var newCurrency = _context.Currency.Add(CurrencyNew);
                _context.SaveChanges();

                return CreatedAtAction(
                        nameof(GetCurrenciesCode),
                        new { c = CurrencyNew.Code },
                        CurrencyNew
                    );
            }

            catch (Exception ex)
            {
                return BadRequest($"Error {ex.Message}");
            }


        }

        [HttpPut("{code}")]
        public IActionResult UpdateCurrency(string code, CreateCurrencyDto dto)
        {
            var currencyid = _context.Currency.FirstOrDefault(i => i.Code == code);

            if(currencyid == null)
            {
                return BadRequest("that currency dont exist");
            }

            currencyid.Name = dto.Name;
            currencyid.IsCrypto = dto.IsCrypto;
            currencyid.IsActive = dto.IsActive;

            _context.SaveChanges();

            return Ok(currencyid);
        }


        [HttpDelete("{code}")]
        public IActionResult DeleteCurrency(string code)
        {
            var currencyid = _context.Currency.FirstOrDefault(i => i.Code == code);
            if (currencyid == null)
            {
                return BadRequest("that currency dont exist");
            }

            currencyid.IsActive = false;
            _context.SaveChanges();

            return Ok(currencyid);
        }
    }
}
