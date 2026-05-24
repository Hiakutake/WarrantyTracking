using Moq;
using AutoMapper;
using Microsoft.Extensions.Logging;
using Data.Entities;
using Repository.Interfaces;
using Services.DTOs;
using Services.Implementations;
using Services.Mappings;

namespace UnitTests.Services
{
    public class CustomerServiceTests
    {
        private readonly Mock<ICustomerRepository> _mockRepo;
        private readonly IMapper _mapper;
        private readonly Mock<ILogger<CustomerService>> _mockLogger;
        private readonly CustomerService _service;

        public CustomerServiceTests()
        {
            _mockRepo = new Mock<ICustomerRepository>();
            _mockLogger = new Mock<ILogger<CustomerService>>();
            
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });
            _mapper = config.CreateMapper();
            
            _service = new CustomerService(_mockRepo.Object, _mapper, _mockLogger.Object);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllCustomers()
        {
            // Arrange
            var customers = new List<Customer>
            {
                new Customer { Id = 1, FirstName = "Иван", LastName = "Петров", Email = "ivan@test.com" },
                new Customer { Id = 2, FirstName = "Елена", LastName = "Сидорова", Email = "elena@test.com" }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(customers);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Equal("Иван Петров", result.First().FullName);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ShouldReturnCustomer()
        {
            // Arrange
            var customer = new Customer { Id = 1, FirstName = "Иван", LastName = "Петров", Email = "ivan@test.com" };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(customer);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Иван Петров", result!.FullName);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ShouldReturnNull()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Customer?)null);

            // Act
            var result = await _service.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_ShouldReturnCreatedCustomer()
        {
            // Arrange
            var createDto = new CreateCustomerDto
            {
                FirstName = "Тест",
                LastName = "Тестов",
                Email = "test@test.com"
            };
            var customer = new Customer { Id = 1, FirstName = "Тест", LastName = "Тестов", Email = "test@test.com" };
            _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Customer>())).ReturnsAsync(customer);

            // Act
            var result = await _service.CreateAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Тест Тестов", result.FullName);
        }

        [Fact]
        public async Task DeleteAsync_ShouldCallRepositoryDelete()
        {
            // Arrange
            _mockRepo.Setup(r => r.DeleteAsync(1));

            // Act
            await _service.DeleteAsync(1);

            // Assert
            _mockRepo.Verify(r => r.DeleteAsync(1), Times.Once);
        }
    }
}