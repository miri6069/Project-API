using project.DTOs;
using project.Models;

namespace project.Interfaces
{
    public interface IRaffleRepository
    {
        Task SaveRaffleResults(IEnumerable<Raffle> raffles);
        
    }
}
