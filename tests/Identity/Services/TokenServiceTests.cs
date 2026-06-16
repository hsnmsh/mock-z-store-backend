using System.Threading.Tasks;
using Moq;
using Xunit;
using MockZStore.Modules.Identity.Service.Services;

namespace MockZStore.UnitTests.Identity.Services
{
    public class TokenServiceTests
    {
        [Fact]
        public async Task Mocked_ITokenService_Returns_Configured_Token()
        {
            var mock = new Mock<ITokenService>();

            mock
                .Setup(x => x.GenerateTokenAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<System.Collections.Generic.IEnumerable<string>>(), It.IsAny<System.Collections.Generic.IDictionary<string, string>>()))
                .ReturnsAsync("mocked-access-token");

            var token = await mock.Object.GenerateTokenAsync("user-id", "email@domain.test");

            Assert.Equal("mocked-access-token", token);
        }
    }
}
