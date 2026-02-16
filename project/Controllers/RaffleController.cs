using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using project.DTOs;
using project.Interfaces;

namespace project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RaffleController: ControllerBase
    {
        private readonly IRaffleService _raffleService;
        public RaffleController(
              IRaffleService raffleService)
        { 
              _raffleService = raffleService;
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("MakeRaffle")]
        public async Task<ActionResult<IEnumerable<RaffleResponseDto>>> MakeRaffle()
        {
            var raffle=await _raffleService.MakeRaffle();
            return Ok(raffle);
        }

        [HttpPost("run-raffle")]
        public async Task<IActionResult> RunRaffle()
        {
            // א. מריצים את ההגרלה - כאן חוזר ה-DTO מה-Service שלך
            var raffleResults = await _raffleService.MakeRaffle();

            if (raffleResults == null || !raffleResults.Any())
                return BadRequest("No raffles were performed.");

            // ב. מעבירים את ה-DTOs לפונקציית הדוח
            var csvFile = _raffleService.CreateCsvFromRaffleList(raffleResults);


            // ג. מחזירים את הקובץ להורדה
            return File(csvFile, "text/csv", $"RaffleResults_{DateTime.Now:yyyyMMdd}.csv");
        }

    }
}
