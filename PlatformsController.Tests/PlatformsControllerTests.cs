using AdService.Controllers;
using Xunit;

namespace PlatformsController.Tests
{
    public class PlatformsControllerTests
    {
        [Fact]
        public void ReplaceAllShouldPlatforms()

        {
            var platforms = new List<AdPlatform>
            {
            new AdPlatform { Name = "Billboard", Location = "Moscow" },
            new AdPlatform { Name = "Billboard1", Location = "SPb" }
            };

            PlatformStorage.ReplaceAll(platforms);
            var Moscow = PlatformStorage.GetByLocation("Moscow").ToList();
            Assert.Single(Moscow);
            Assert.Equal("Billboard", Moscow[0].Name);

            var Spb = PlatformStorage.GetByLocation("SPb").ToList();
            Assert.Single(Spb);
            Assert.Equal("Billboard1",Spb[0].Name);
        }
        [Fact]
        public void GetByLocationMustEmptyWhenNotFounf()
        {
            var result = PlatformStorage.GetByLocation("Non");
            Assert.Empty(result);
        }
        
       
    }
}
