using Service;

namespace MyStore.Tests.UnitTests.Services
{
    public class PasswordServiceTests
    {
        private const int MinimumPasswordStrength = 2;
        private const string WeakPassword = "123";
        private const string StrongPassword = "Violet-Harbor-Lantern-82!";

        private readonly PasswordService _passwordService = new PasswordService();

        [Fact]
        public void CheckPasswordStrength_WeakPassword_ScoresBelowMinimum()
        {
            int score = _passwordService.CheckPasswordStrength(WeakPassword);

            Assert.True(score < MinimumPasswordStrength);
        }

        [Fact]
        public void CheckPasswordStrength_StrongPassword_ScoresAtLeastMinimum()
        {
            int score = _passwordService.CheckPasswordStrength(StrongPassword);

            Assert.True(score >= MinimumPasswordStrength);
        }
    }
}
