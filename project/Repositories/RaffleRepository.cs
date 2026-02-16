using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Interfaces;
using project.Models;

namespace project.Repositories
{
    public class RaffleRepository:IRaffleRepository
    {
        private readonly ApplicationDbContext _context;
        public RaffleRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task SaveRaffleResults(IEnumerable<Raffle> raffles)
        {
            await _context.Raffles.AddRangeAsync(raffles);
            await _context.SaveChangesAsync();
        }
    }
}
