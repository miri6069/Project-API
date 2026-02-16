using  project.DTOs;
using project.Interfaces;
using project.Models;
using project.Repositories;

namespace project.Services
{
    public class SponsorService : ISponsorService
    {
        private readonly ISponsorRepository _sponsorRepository;
        public SponsorService(ISponsorRepository sponsorRepository)
        {
            _sponsorRepository = sponsorRepository;
        }
        public async Task<IEnumerable<SponsorResponseDto>> GetAllSponsorsAsync()
        {
            var sponsors = await _sponsorRepository.GetAllSponsorsAsync();
            return sponsors.Select(MapToResponseDto);

        }
        public async Task<SponsorResponseDto> GetSponsorsByIdAsync(int id)
        {
            var sponsor = await _sponsorRepository.GetSponsorsByIdAsync(id);
            if (sponsor == null) return null;
            return MapToResponseDto(sponsor);
        }
        public async Task<SponsorResponseDto> AddSponsorAsync(SponsorCreateDto createDto)
        {
            var newSponsor = new Sponsor
            {
                FullName = createDto.FullName,
                Email = createDto.Email
            };
            var addedSponsor = await _sponsorRepository.AddSponsorAsync(newSponsor);
            return MapToResponseDto(addedSponsor);

        }

        public async Task<bool> DeleteSponsorAsync(int id)
        {
            return await _sponsorRepository.DeleteSponsorAsync(id);
        }
        public async Task<bool> UpdateSponsorAsync(int id,SponsorUpdateDto sponsorUpdate)
        {
            var existingSponsors = await _sponsorRepository.GetSponsorsByIdAsync(id);
            if (existingSponsors == null) return false;
            if(sponsorUpdate.FullName!=null) existingSponsors.FullName = sponsorUpdate.FullName;
            if(sponsorUpdate.Email!=null) existingSponsors.Email = sponsorUpdate.Email;
            return await _sponsorRepository.UpdateSponsorAsync(existingSponsors);
        }
        public async Task<SponsorResponseDto> GetSponsorByNameAsync(string name)
        {
            var sponsor = await _sponsorRepository.GetSponsorByNameAsync(name);
            if(sponsor == null) return null;
            return MapToResponseDto(sponsor);
        }
        public async Task<SponsorResponseDto?> GetSponsorByEmailAsync(string email)
        {
            var sponsor = await _sponsorRepository.GetSponsorByEmailAsync(email);
            if(sponsor == null) return null;
            return MapToResponseDto(sponsor);
        }
        public async Task<SponsorResponseDto?> GetSponsorByProductAsync(string product)
        {
            var sponsor = await _sponsorRepository.GetSponsorByProductAsync(product);
            if(sponsor == null) return null;
            return MapToResponseDto(sponsor);
        }
        private static SponsorResponseDto MapToResponseDto(Sponsor sponsor)
        {
            return new SponsorResponseDto
            {
                Id = sponsor.Id,
                FullName = sponsor.FullName,
                Email = sponsor.Email,
                Products = sponsor.Products?.Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = (decimal)p.Price,
                    NumOfBuyers= p.NumOfBuyers,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category?.Name,
                    SponsorId = p.SponsorId,
                    SponsorName = p.Sponsor != null ? p.Sponsor.FullName : string.Empty,
                    ImageUrl= p.ImageUrl


                }).ToList() ?? new List<ProductResponseDto>()

            };
        }
    }
}