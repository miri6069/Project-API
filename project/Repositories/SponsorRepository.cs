using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Interfaces;
using project.Models;

namespace project.Repositories
{
    public class SponsorRepository : ISponsorRepository
    {
        private readonly ApplicationDbContext _context;

        public SponsorRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Sponsor>> GetAllSponsorsAsync()
        {
            return await _context.Sponsors
                .Include(s => s.Products)
                .ToListAsync();
        }
        public async Task<Sponsor?> GetSponsorsByIdAsync(int id)
        {
            return await _context.Sponsors
                .FirstOrDefaultAsync(s => s.Id == id);
        }
        public async Task<Sponsor> AddSponsorAsync(Sponsor sponsor)
        {
            _context.Sponsors.Add(sponsor);
            await _context.SaveChangesAsync();
            return sponsor;
        }
        public async Task<bool> DeleteSponsorAsync(int id)
        {
            var sponsor = await _context.Sponsors.FindAsync(id);
            if (sponsor == null)
                return false;
            _context.Sponsors.Remove(sponsor);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateSponsorAsync(Sponsor sponsor)
        {
            var existingSponsor = await _context.Sponsors.FindAsync(sponsor.Id);
            if (existingSponsor == null)
                return false;
            existingSponsor.FullName = sponsor.FullName;
            existingSponsor.Email = sponsor.Email;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<Sponsor?> GetSponsorByNameAsync(string name)
        {
            return await _context.Sponsors
                .FirstOrDefaultAsync(s => s.FullName == name);
        }
        public async Task<Sponsor?> GetSponsorByEmailAsync(string email)
        {
            return await _context.Sponsors
                .FirstOrDefaultAsync(s => s.Email == email);
        }
        public async Task<Sponsor?> GetSponsorByProductAsync(string product)
        {
            return await _context.Sponsors.
                Include(s => s.Products)
                .FirstOrDefaultAsync(s => s.Products.Any(p => p.Name == product));
        }
    }
}
