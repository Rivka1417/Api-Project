using Entity;

namespace MyStore.Tests.IntegrationTests.Infrastructure
{
    public static class TestData
    {
        public const string StrongPassword = "Violet-Harbor-Lantern-82!";
        public const string WeakPassword = "123";
        public const string FirstName = "Test";
        public const string LastName = "User";

        // Each test gets its own email, so tests that share the database don't clash.
        public static string UniqueEmail()
        {
            return $"user-{Guid.NewGuid():N}@test.com";
        }

        public static User NewUser()
        {
            return new User { Email = UniqueEmail(), FirstName = FirstName, LastName = LastName, Password = StrongPassword };
        }
    }
}
