using project.DTOs;
using project.Interfaces;
using project.Models;
using System.Text;

namespace project.Services
{
    public class RaffleService : IRaffleService
    {
        private readonly IProductRepository _productRepository;
        private readonly IRaffleRepository raffleRepository;

        public RaffleService(IProductRepository productRepository, IRaffleRepository raffleRepository)
        {
            _productRepository = productRepository;
            this.raffleRepository = raffleRepository;
        }

        public async Task<IEnumerable<RaffleResponseDto>> MakeRaffle()
        {
            var products = await _productRepository.GetAllProductsWithBuyers();
            var raffle = new List<Raffle>();
            Random rand = new Random();
            foreach (var p in products)
            {
               var raffleBox = p.OrderItems
                    .Where(products => products.Order.IsComplete)
                    .SelectMany(oi => Enumerable.Repeat(oi.Order?.User, oi.Quantity))
                    .ToList();
                if(raffleBox.Any())
                {
                    int winnerId = raffleBox[rand.Next(raffleBox.Count)].Id;
                    raffle.Add(new Raffle
                    {
                        ProductId = p.Id,
                        Product= p,
                        UserId = winnerId,
                        User= raffleBox.FirstOrDefault(u => u.Id == winnerId)

                    });
                    p.IsDrawn = true;
                }
            }
            await raffleRepository.SaveRaffleResults(raffle);
            bool updateResult = await _productRepository.UpdateIsDrawn();
            return raffle.Select(r => new RaffleResponseDto
            {
                Id= r.Id,
                ProductId = r.ProductId,
                ProductName = r.Product?.Name,
                UserId = r.UserId,
                UserName= r.User != null ? $"{r.User.FirstName} {r.User.LastName}" : string.Empty

            });
            
        }
        public byte[] CreateCsvFromRaffleList(IEnumerable<RaffleResponseDto> raffles)
        {
            var csv = new StringBuilder();
            // כותרות הדוח
            csv.AppendLine("Product ID,Winner User ID,Draw Date");

            foreach (var r in raffles)
            {
                // הוספת שורה לכל תוצאה
                csv.AppendLine($"{r.ProductId},{r.UserId},{r.ProductName},{r.UserName}");
            }

            // הוספת BOM לעברית תקינה והמרה למערך בייטים
            var bom = new byte[] { 0xEF, 0xBB, 0xBF };
            var content = Encoding.UTF8.GetBytes(csv.ToString());
            return bom.Concat(content).ToArray();
        }
    }
}

