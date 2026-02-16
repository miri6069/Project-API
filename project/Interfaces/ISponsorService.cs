using project.DTOs;


namespace project.Interfaces
{
    public interface ISponsorService
    {
        Task<IEnumerable<SponsorResponseDto>> GetAllSponsorsAsync();
        Task<SponsorResponseDto> GetSponsorsByIdAsync(int id);
        Task<SponsorResponseDto> AddSponsorAsync(SponsorCreateDto sponsorCreateDto);
        Task<bool> DeleteSponsorAsync(int id);
        Task<bool> UpdateSponsorAsync(int id, SponsorUpdateDto sponsorUpdate);
        Task<SponsorResponseDto> GetSponsorByNameAsync(string name);
        Task<SponsorResponseDto?> GetSponsorByEmailAsync(string email);
        Task<SponsorResponseDto?> GetSponsorByProductAsync(string product);
    }
}
