using project.Models;

namespace project.Interfaces
{
    public interface ISponsorRepository
    {
        Task<IEnumerable<Sponsor>> GetAllSponsorsAsync();
        Task<Sponsor?> GetSponsorsByIdAsync(int id);
        Task<Sponsor> AddSponsorAsync(Sponsor sponsor);
        Task<bool> DeleteSponsorAsync(int id);
        Task<bool> UpdateSponsorAsync(Sponsor sponsor);
        Task<Sponsor> GetSponsorByNameAsync(string name);
        Task<Sponsor?> GetSponsorByEmailAsync(string email);
        Task<Sponsor?> GetSponsorByProductAsync(string product);

    }
}
