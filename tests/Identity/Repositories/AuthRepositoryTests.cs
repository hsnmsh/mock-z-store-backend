using System.Threading.Tasks;
using Moq;
using Xunit;
using MockZStore.Modules.Identity.Service.Repositories;
using MockZStore.Modules.Identity.Service.Models;

namespace MockZStore.UnitTests.Identity.Repositories
{
    public class AuthRepositoryTests
    {
        [Fact]
        public async Task Mocked_IAuthRepository_Returns_TokenResponse()
        {
            var mock = new Mock<IAuthRepository>();

            var expected = new TokenResponse
            {
                AccessToken = "access-token",
                RefreshToken = "refresh-token",
                FirstName = "John",
                LastName = "Doe",
                UserName = "johndoe@example.com"
            };

            mock
                .Setup(x => x.LoginAsync(It.IsAny<MockZStore.Modules.Identity.Service.Models.LoginRequest>()))
                .ReturnsAsync(expected);

            var result = await mock.Object.LoginAsync(new MockZStore.Modules.Identity.Service.Models.LoginRequest { Email = "johndoe@example.com", Password = "password" });

            Assert.Equal(expected.AccessToken, result.AccessToken);
            Assert.Equal(expected.RefreshToken, result.RefreshToken);
            Assert.Equal(expected.FirstName, result.FirstName);
            Assert.Equal(expected.LastName, result.LastName);
            Assert.Equal(expected.UserName, result.UserName);
        }
    }
}
