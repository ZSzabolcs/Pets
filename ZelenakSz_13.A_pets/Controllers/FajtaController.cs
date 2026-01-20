using Microsoft.AspNetCore.Mvc;
using ZelenakSz_13.A_pets.Models;

namespace ZelenakSz_13.A_pets.Controllers
{
    public class FajtaController : Controller
    {
        private readonly PetsContext _context;

        public FajtaController(PetsContext context)
        {
            _context = context;
        }

        [HttpGet("Fajta/GetAll")]
        public async Task<ActionResult> GetFajta()
        {
            var fajtak = _context.Fajta.ToList();

            try
            {
                return Ok(fajtak);
            }

            catch (Exception ex)
            {

                return BadRequest(new Fajta[1] { new Fajta() { Id = -1, Megnevezes = ex.Message } });
            }
        }
    }
}
