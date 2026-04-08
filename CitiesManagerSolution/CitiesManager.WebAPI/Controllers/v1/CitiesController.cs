using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CitiesManager.WebAPI.DatabaseContext;
using CitiesManager.WebAPI.Models;
using Asp.Versioning;

namespace CitiesManager.WebAPI.Controllers.v1
{
    [ApiExplorerSettings(GroupName = "v1")]  // ← add this

    [ApiVersion("1.0")]
    public class CitiesController : CustomControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CitiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Cities
        /// <summary>
        /// An Action method to get all cities from database (including city id and 
        /// city name)ff.
        /// </summary>
        /// <returns>All Cities in the table</returns>
        [HttpGet]
        //Produces("application/xml")]
        public async Task<ActionResult<IEnumerable<City>>> GetCities()
        {
            return await _context.Cities.ToListAsync();
        }

        // GET: api/Cities/5
        [HttpGet("{id}")]
        public async Task<ActionResult<City>> GetCity(Guid id)
        {
            var city = await _context.Cities.FindAsync(id);

            if (city == null)
            {
                return NotFound();
            }

            return city;
        }

        // PUT: api/Cities/5
        [HttpPut("{cityId}")]
        public async Task<IActionResult> PutCity(Guid cityId,[Bind(nameof(City.CiytId), nameof(City.CityName))] City city)
        {
            if (cityId != city.CiytId)
            {
                return Problem(detail: "Invalid City ID", statusCode: 400); 
            }

            var existingCity =  await _context.Cities.FindAsync(cityId);
            
            if(existingCity == null)
            {
                return NotFound();
            }

            existingCity.CityName = city.CityName;
            try
            {
                await _context.SaveChangesAsync();
            }
            //you will get this exception if city object was updated by another user 
            //at same time
            catch (DbUpdateConcurrencyException)
            {
                if (!CityExists(cityId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Cities
        [HttpPost]
        public async Task<ActionResult<City>> PostCity([Bind(nameof(City.CiytId), 
            nameof(City.CityName))]City city)
        {
            _context.Cities.Add(city);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCity", new { CityiId = city.CiytId }, city);
        }

        // DELETE: api/Cities/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCity(Guid id)
        {
            var city = await _context.Cities.FindAsync(id);
            if (city == null)
            {
                return NotFound();
            }

            _context.Cities.Remove(city);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CityExists(Guid id)
        {
            return _context.Cities.Any(e => e.CiytId == id);
        }
    }
}
