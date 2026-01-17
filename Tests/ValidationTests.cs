using System.ComponentModel.DataAnnotations;
using SafeVault.Backend.Models;
using Xunit;

namespace SafeVault.Tests
{
    public class ValidationTests
    {
        [Fact]
        public void Secret_WithEmptyKey_IsInvalid()
        {
            var s = new Secret { Key = "", Value = "secret" };
            var ctx = new ValidationContext(s);
            var results = new List<ValidationResult>();
            var valid = Validator.TryValidateObject(s, ctx, results, true);
            Assert.False(valid);
            Assert.Contains(results, r => r.MemberNames.Contains("Key"));
        }

        [Fact]
        public void Secret_WithLongValue_IsInvalid()
        {
            var s = new Secret { Key = "k", Value = new string('a', 3000) };
            var ctx = new ValidationContext(s);
            var results = new List<ValidationResult>();
            var valid = Validator.TryValidateObject(s, ctx, results, true);
            Assert.False(valid);
            Assert.Contains(results, r => r.MemberNames.Contains("Value"));
        }
    }
}
