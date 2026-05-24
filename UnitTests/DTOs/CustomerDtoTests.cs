using System.ComponentModel.DataAnnotations;
using Services.DTOs;

namespace UnitTests.DTOs
{
    public class CustomerDtoTests
    {
        [Fact]
        public void CreateCustomerDto_ValidData_ShouldPassValidation()
        {
            // Arrange
            var dto = new CreateCustomerDto
            {
                FirstName = "Иван",
                LastName = "Петров",
                Email = "ivan@test.com",
                Phone = "+79991234567"
            };

            // Act
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(dto, new ValidationContext(dto), validationResults, true);

            // Assert
            Assert.True(isValid);
            Assert.Empty(validationResults);
        }

        [Fact]
        public void CreateCustomerDto_InvalidData_ShouldReturnValidationErrors()
        {
            // Arrange
            var dto = new CreateCustomerDto
            {
                FirstName = "A",           // слишком короткое
                LastName = "",             // пустое
                Email = "invalid-email",   // некорректный email
                Phone = null
            };

            // Act
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(dto, new ValidationContext(dto), validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.True(validationResults.Count >= 3);
        }

        [Fact]
        public void CreateCustomerDto_MinimumValidData_ShouldPass()
        {
            // Arrange
            var dto = new CreateCustomerDto
            {
                FirstName = "Иван",
                LastName = "Петров",
                Email = "ivan@test.com"
            };

            // Act
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(dto, new ValidationContext(dto), validationResults, true);

            // Assert
            Assert.True(isValid);
        }

        [Fact]
        public void CreateWarrantyDto_InvalidStatus_ShouldFailValidation()
        {
            // Arrange
            var dto = new CreateWarrantyDto
            {
                PurchaseItemId = 1,
                StartDate = DateTime.Now,
                DurationMonths = 12,
                Status = "invalid_status"  // только active/expired/claimed
            };

            // Act
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(dto, new ValidationContext(dto), validationResults, true);

            // Assert
            Assert.False(isValid);
        }

        [Fact]
        public void CreateWarrantyDto_ValidData_ShouldPass()
        {
            // Arrange
            var dto = new CreateWarrantyDto
            {
                PurchaseItemId = 1,
                StartDate = DateTime.Now,
                DurationMonths = 12,
                Status = "active"
            };

            // Act
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(dto, new ValidationContext(dto), validationResults, true);

            // Assert
            Assert.True(isValid);
        }

        [Fact]
        public void CreateWarrantyDto_NegativeDuration_ShouldFail()
        {
            // Arrange
            var dto = new CreateWarrantyDto
            {
                PurchaseItemId = 1,
                StartDate = DateTime.Now,
                DurationMonths = -5,  // отрицательное
                Status = "active"
            };

            // Act
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(dto, new ValidationContext(dto), validationResults, true);

            // Assert
            Assert.False(isValid);
        }
    }
}