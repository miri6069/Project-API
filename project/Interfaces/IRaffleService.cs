using project.DTOs;

namespace project.Interfaces
{
    public interface IRaffleService
    {
        Task<IEnumerable<RaffleResponseDto>> MakeRaffle();
        byte[] CreateCsvFromRaffleList(IEnumerable<RaffleResponseDto> raffles);
    }
}
