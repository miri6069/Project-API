using project.DTOs;
using project.Interfaces;
using project.Models;
using BCrypt.Net;

namespace project.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;
        public UserService(IUserRepository userRepository, ITokenService tokenService, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _configuration = configuration;
        }
        public async Task<IEnumerable<UserResponseWithOrdersDto?>> GetAllActiveUsers()
        {
            var user = await _userRepository.GetAllActiveUsers();
            return user.Select(MapToResponseDto);
        }
        private static UserResponseWithOrdersDto MapToResponseDto(User? user)
        {
            return new UserResponseWithOrdersDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.PhoneNumber,
                Orders = user.Orders.Select(order => new OrderResponseDto
                {
                    Id = order.Id,
                    IsComplete = order.IsComplete,
                    TotalAmount = order.OrderItems.Sum(item => item.UnitPrice * item.Quantity),
                    OrderItems = order.OrderItems.Select(oi => new OrderItemResponseDto
                    {
                        ProductId = (int)oi.ProductId,
                        ProductName = oi.Product?.Name,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.UnitPrice,
                    }).ToList()
                    
                })
                .Where(x=>x.IsComplete)
                .ToList()
            };
        }
        public async Task<IEnumerable<UserResponseToProductDto?>> GetUsersByProduct(int productId)
        {
            var user = await _userRepository.GetUsersByProduct(productId);
            return user.Select(u => MapToResponseDto2(u, productId));

        }
        private static UserResponseToProductDto MapToResponseDto2(User? user, int productId)
        {
            return new UserResponseToProductDto

            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.PhoneNumber,
                Quntity = user.Orders.SelectMany(i => i.OrderItems)
                                .Where(oi => oi.ProductId == productId)
                                        .Sum(oi => oi.Quantity)

            };

        }
        public async Task<UserResponseDto?> AddNewUser(UserRegisterDto user)
        {
            var emailExisted = await _userRepository.IsEmailExistsAsync(user.Email);
            if (emailExisted)
            {
                throw new Exception("Email already exists");
            }
            var userCreated = new User
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.Phone,
                Password = BCrypt.Net.BCrypt.HashPassword(user.Password)

            };
            var newUser = await _userRepository.AddNewUser(userCreated);
            return new UserResponseDto
            {
                Id = newUser.Id,
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                Email = newUser.Email,
                Phone = newUser.PhoneNumber
            };
        }

        public async Task<LoginResponseDto> Login(string email, string password)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                throw new Exception("Invalid email or password.");
            }

            var token = _tokenService.GenerateToken(user.Id, user.Email, user.FirstName, user.LastName,user.IsAdmin);
            var expiryMinutes = _configuration.GetValue<int>("JwtSettings:ExpiryMinutes", 60);
            return new LoginResponseDto
            {
                Token = token,
                TokenType = "Bearer",
                ExpiresIn = expiryMinutes * 60,
                User = new UserResponseDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    Phone = user.PhoneNumber
                }
            };
        }
        



    }
}
