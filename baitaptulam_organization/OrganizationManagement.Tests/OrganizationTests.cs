using baitaptulam_organization;
using OrganizationManagement;
using Xunit;

namespace OrganizationManagement.Tests
{
    /// <summary>
    /// Unit Tests cho Organization Validation
    /// Bao gồm 11 test cases validation (TC02-TC13)
    /// </summary>
    public class OrganizationTests
    {
        #region Organization Name Tests

        // TC02: OrgName để trống
        [Fact]
        [Trait("Category", "OrgName")]
        public void TC02_ValidateOrgName_WithEmptyName_ReturnsRequiredError()
        {
            // Arrange
            string orgName = "";

            // Act
            string result = Organization.ValidateOrgName(orgName);

            // Assert
            Assert.Equal("Organization Name is required", result);
        }

        // TC03: OrgName quá ngắn (< 3 ký tự)
        [Fact]
        [Trait("Category", "OrgName")]
        public void TC03_ValidateOrgName_WithShortName_ReturnsBetweenError()
        {
            // Arrange
            string orgName = "AB"; // 2 ký tự

            // Act
            string result = Organization.ValidateOrgName(orgName);

            // Assert
            Assert.Equal("Organization Name must be between 3 and 255 characters", result);
        }

        // TC04: OrgName quá dài (> 255 ký tự)
        [Fact]
        [Trait("Category", "OrgName")]
        public void TC04_ValidateOrgName_WithLongName_ReturnsBetweenError()
        {
            // Arrange
            string orgName = new string('A', 256); // 256 ký tự

            // Act
            string result = Organization.ValidateOrgName(orgName);

            // Assert
            Assert.Equal("Organization Name must be between 3 and 255 characters", result);
        }

        // TC05: OrgName đúng 3 ký tự (boundary min)
        [Fact]
        [Trait("Category", "OrgName")]
        public void TC05_ValidateOrgName_With3Characters_ReturnsNull()
        {
            // Arrange
            string orgName = "ABC"; // Đúng 3 ký tự

            // Act
            string result = Organization.ValidateOrgName(orgName);

            // Assert
            Assert.Null(result); // Null nghĩa là valid
        }

        // TC06: OrgName đúng 255 ký tự (boundary max)
        [Fact]
        [Trait("Category", "OrgName")]
        public void TC06_ValidateOrgName_With255Characters_ReturnsNull()
        {
            // Arrange
            string orgName = new string('A', 255); // Đúng 255 ký tự

            // Act
            string result = Organization.ValidateOrgName(orgName);

            // Assert
            Assert.Null(result); // Null nghĩa là valid
        }

        #endregion

        #region Email Tests

        // TC08: Email không đúng định dạng
        [Fact]
        [Trait("Category", "Email")]
        public void TC08_ValidateEmail_WithInvalidFormat_ReturnsInvalidError()
        {
            // Arrange
            string email = "invalid-email"; // Không có @ và .

            // Act
            string result = Organization.ValidateEmail(email);

            // Assert
            Assert.Equal("Invalid email format", result);
        }

        // TC09: Email đúng định dạng
        [Fact]
        [Trait("Category", "Email")]
        public void TC09_ValidateEmail_WithValidFormat_ReturnsNull()
        {
            // Arrange
            string email = "test@example.com";

            // Act
            string result = Organization.ValidateEmail(email);

            // Assert
            Assert.Null(result); // Null nghĩa là valid
        }

        #endregion

        #region Phone Tests

        // TC10: Phone quá ngắn (< 10 ký tự)
        [Fact]
        [Trait("Category", "Phone")]
        public void TC10_ValidatePhone_WithShortPhone_ReturnsBetweenError()
        {
            // Arrange
            string phone = "123456789"; // 9 ký tự

            // Act
            string result = Organization.ValidatePhone(phone);

            // Assert
            Assert.Equal("Phone must be between 10 and 12 digits", result);
        }

        // TC11: Phone quá dài (> 10 ký tự)
        [Fact]
        [Trait("Category", "Phone")]
        public void TC11_ValidatePhone_WithLongPhone_ReturnsBetweenError()
        {
            // Arrange
            string phone = "12345678901"; // 11 ký tự

            // Act
            string result = Organization.ValidatePhone(phone);

            // Assert
            Assert.Equal("Phone must be between 9 and 12 digits", result);
        }

        // TC12: Phone có ký tự không phải số
        [Fact]
        [Trait("Category", "Phone")]
        public void TC12_ValidatePhone_WithNonDigits_ReturnsDigitsOnlyError()
        {
            // Arrange
            string phone = "012345abcd"; // Có chữ cái

            // Act
            string result = Organization.ValidatePhone(phone);

            // Assert
            Assert.Equal("Phone must contain only digits", result);
        }

        // TC13: Phone đúng 10 ký tự (boundary min)
        [Fact]
        [Trait("Category", "Phone")]
        public void TC13_ValidatePhone_With9Digits_ReturnsNull()
        {
            // Arrange
            string phone = "0123456789"; // Đúng 10 ký tự

            // Act
            string result = Organization.ValidatePhone(phone);

            // Assert
            Assert.Null(result); // Null nghĩa là valid
        }

        #endregion

        #region Theory Tests - Multiple Cases

        /// <summary>
        /// Test nhiều trường hợp OrgName cùng lúc
        /// </summary>
        [Theory]
        [InlineData("", "Organization Name is required")] // Empty
        [InlineData("  ", "Organization Name is required")] // Whitespace
        [InlineData("AB", "Organization Name must be between 3 and 255 characters")] // Too short
        [InlineData("A", "Organization Name must be between 3 and 255 characters")] // 1 char
        [InlineData("ABC", null)] // Valid 3 chars
        [InlineData("Valid Company Name", null)] // Valid normal
        [InlineData("Company With Numbers 123", null)] // Valid with numbers
        [Trait("Category", "OrgName")]
        public void ValidateOrgName_WithVariousInputs_ReturnsExpectedResult(string orgName, string expected)
        {
            // Act
            string result = Organization.ValidateOrgName(orgName);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Test nhiều trường hợp Email cùng lúc
        /// </summary>
        [Theory]
        [InlineData("", null)] // Empty - Email is optional
        [InlineData("  ", null)] // Whitespace - Email is optional
        [InlineData("test@example.com", null)] // Valid
        [InlineData("user.name@company.co.uk", null)] // Valid complex
        [InlineData("invalid", "Invalid email format")] // No @ and .
        [InlineData("invalid@", "Invalid email format")] // No domain
        [InlineData("@invalid.com", "Invalid email format")] // No username
        [InlineData("invalid.com", "Invalid email format")] // No @
        [Trait("Category", "Email")]
        public void ValidateEmail_WithVariousInputs_ReturnsExpectedResult(string email, string expected)
        {
            // Act
            string result = Organization.ValidateEmail(email);

            // Assert
            Assert.Equal(expected, result);
        }

        
    }
}