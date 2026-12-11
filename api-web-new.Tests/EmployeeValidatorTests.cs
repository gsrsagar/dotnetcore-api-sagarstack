using api_web_new.csproj.Domain.DTO.Request;
using api_web_new.csproj.Domain.Validators;
using System.ComponentModel.DataAnnotations;

namespace api_web_new.Tests
{
    public class EmployeeValidatorTests
    {
        private readonly EmployeeValidator _validator = new();

        [Fact]
        public void Validate_WithValidDto_ReturnsSuccess()
        {
            var dto = new EmployeeRequestDTO
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com"
            };

            var result = _validator.Validate(dto);

            Assert.Equal(ValidationResult.Success, result);
        }

        [Theory]
        [InlineData("", "Doe", "john@example.com", "First name is required.")]
        [InlineData("John", "", "john@example.com", "Last name is required.")]
        [InlineData("John", "Doe", "", "A valid email is required.")]
        [InlineData("John", "Doe", "invalid-email", "A valid email is required.")]
        public void Validate_WithInvalidDto_ReturnsExpectedError(string firstName, string lastName, string email, string expectedMessage)
        {
            var dto = new EmployeeRequestDTO
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email
            };

            var result = _validator.Validate(dto);

            Assert.NotNull(result);
            Assert.NotEqual(ValidationResult.Success, result);
            Assert.Equal(expectedMessage, result!.ErrorMessage);
        }
    }
}
