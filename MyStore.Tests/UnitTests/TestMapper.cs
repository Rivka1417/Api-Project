using AutoMapper;

namespace MyStore.Tests.UnitTests
{
    // Uses the app's real AutoMapping profile, so controller tests also catch mapping mistakes.
    public static class TestMapper
    {
        public static IMapper Create()
        {
            MapperConfiguration configuration = new MapperConfiguration(config => config.AddProfile<AutoMapping>());
            return configuration.CreateMapper();
        }
    }
}
