using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using project.DTOs;
using project.Interfaces;
using Microsoft.Extensions.Logging;


namespace project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SponsorController: ControllerBase
    {
        private readonly ISponsorService _sponsorService;
        private readonly ILogger _logger;
        public SponsorController(
            ISponsorService sponsorServices,ILogger <SponsorController> logger
            )   
        {
            _sponsorService = sponsorServices;
            _logger = logger; // הזרקת הלוגר
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("GetAllSponsors")]
        public async Task<ActionResult<IEnumerable<SponsorResponseDto>>>GetAllSponsors()
        {
            _logger.LogInformation("שליפת כל הספונסרים למכירה הסינית.");
            var sponsors = await _sponsorService.GetAllSponsorsAsync();
            return Ok(sponsors);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("GetSponsorById/{id}")]
        public async Task<ActionResult<SponsorResponseDto>> GetSponsorById(int id)
        {

            var sponsor = await _sponsorService.GetSponsorsByIdAsync(id);
            if (sponsor == null)
            {
                _logger.LogWarning("ספונסר עם מזהה {SponsorId} לא נמצא במערכת.", id);
                return NotFound();
            }
            return Ok(sponsor);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("AddSponsor")]
        public async Task<ActionResult<SponsorResponseDto>> AddSponsor([FromBody] SponsorCreateDto sponsorCreateDto)
        {
            var addedSponsor = await _sponsorService.AddSponsorAsync(sponsorCreateDto);
            return Ok(addedSponsor);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete]
        [Route("DeleteSponsor/{id}")]
        public async Task<ActionResult> DeleteSponsor(int id)
        {
            var result = await _sponsorService.DeleteSponsorAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
        [Authorize(Roles = "Admin")]
        [HttpPut]
        [Route("UpdateSponsor")]
        public async Task<ActionResult> UpdateSponsor(int id,[FromBody] SponsorUpdateDto sponsorUpdateDto)
        {
            var sponsor=await _sponsorService.GetSponsorsByIdAsync(id);
            var result = await _sponsorService.UpdateSponsorAsync(id,sponsorUpdateDto);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("GetSponsorByName/{name}")]
        public async Task<ActionResult<SponsorResponseDto>> GetSponsorByName(string name)
        {
            var sponsor = await _sponsorService.GetSponsorByNameAsync(name);
            if (sponsor == null)
            {
                return NotFound();
            }
            return Ok(sponsor);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("GetSponsorByEmail/{email}")]
        public async Task<ActionResult<SponsorResponseDto>> GetSponsorByEmail(string email)
        {
            var sponsor = await _sponsorService.GetSponsorByEmailAsync(email);
            if (sponsor == null)
            {
                return NotFound();
            }
            return Ok(sponsor);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("GetSponsorByProduct/{product}")]
        public async Task<ActionResult<SponsorResponseDto>> GetSponsorByProduct(string product)
        {
            var sponsor = await _sponsorService.GetSponsorByProductAsync(product);
            if (sponsor == null)
            {
                return NotFound();
            }
            return Ok(sponsor);
        }


    }
}
