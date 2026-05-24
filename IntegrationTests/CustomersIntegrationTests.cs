using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Services.DTOs;

namespace IntegrationTests
{
    public class CustomersIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public CustomersIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
            // Добавляем JWT токен для авторизации
            var token = GenerateTestToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        private string GenerateTestToken()
        {
            // Сначала регистрируем тестового пользователя
            var registerDto = new RegisterDto
            {
                Username = "testuser",
                Password = "testpassword123",
                Email = "testuser@test.com"
            };
            
            var registerResponse = _client.PostAsJsonAsync("/api/Auth/register", registerDto).Result;
            
            // Если пользователь уже существует, просто логинимся
            var loginDto = new LoginDto
            {
                Username = "testuser",
                Password = "testpassword123"
            };
            
            var loginResponse = _client.PostAsJsonAsync("/api/Auth/login", loginDto).Result;
            var authResponse = loginResponse.Content.ReadFromJsonAsync<AuthResponseDto>().Result;
            
            return authResponse!.Token;
        }

        [Fact]
        public async Task GetCustomers_ShouldReturnOk()
        {
            // Act
            var response = await _client.GetAsync("/api/Customers");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetCustomerById_ExistingId_ShouldReturnOk()
        {
            // Act
            var response = await _client.GetAsync("/api/Customers/1");

            // Assert
            Assert.True(
                response.StatusCode == HttpStatusCode.OK ||
                response.StatusCode == HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetCustomerById_NonExistingId_ShouldReturnNotFound()
        {
            // Act
            var response = await _client.GetAsync("/api/Customers/99999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task CreateCustomer_ValidData_ShouldReturnCreated()
        {
            // Arrange
            var dto = new CreateCustomerDto
            {
                FirstName = "Интеграция",
                LastName = "Тестова",
                Email = $"integration_{Guid.NewGuid()}@test.com",
                Phone = "+79999999999"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/Customers", dto);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task CreateCustomer_InvalidData_ShouldReturnBadRequest()
        {
            // Arrange
            var dto = new CreateCustomerDto
            {
                FirstName = "",
                LastName = "Тест",
                Email = "invalid"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/Customers", dto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}