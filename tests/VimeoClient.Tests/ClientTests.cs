namespace Mafesoft.VimeoClient.Tests
{
    using System;
    using System.Net.Http;
    using Mafesoft.VimeoClient.Tests.Infrastructure;

    public class ClientTests
    {
        [Fact]
        public void Properties_HaveTheVimeoDefaults()
        {
            var properties = new VimeoProperties();

            Assert.Equal("https://api.vimeo.com", properties.EndPoint);
            Assert.Equal("3.4", properties.ApiVersion);
            Assert.Equal("application/vnd.vimeo.*+json;version=3.4", properties.AcceptHeader);
            Assert.False(properties.SkipCertificateValidation);
            Assert.Empty(properties.ValidCertificates);
        }

        [Fact]
        public void Debug_IsTheOldNameOfSkipCertificateValidation()
        {
#pragma warning disable CS0618 // Debug is obsolete
            var properties = new VimeoProperties { Debug = true };
            Assert.True(properties.SkipCertificateValidation);

            properties.SkipCertificateValidation = false;
            Assert.False(properties.Debug);
#pragma warning restore CS0618
        }

        [Theory]
        [InlineData("A1B2C3D4E5F60718293A4B5C6D7E8F9012345678", "A1B2C3D4E5F60718293A4B5C6D7E8F9012345678", true)]
        [InlineData("A1B2C3D4E5F60718293A4B5C6D7E8F9012345678", "a1b2c3d4e5f60718293a4b5c6d7e8f9012345678", true)]
        [InlineData("A1B2C3D4E5F60718293A4B5C6D7E8F9012345678", "A1:B2:C3:D4:E5:F6:07:18:29:3A:4B:5C:6D:7E:8F:90:12:34:56:78", true)]
        [InlineData("A1B2C3D4E5F60718293A4B5C6D7E8F9012345678", "a1 b2 c3 d4 e5 f6 07 18 29 3a 4b 5c 6d 7e 8f 90 12 34 56 78", true)]
        [InlineData("A1B2C3D4E5F60718293A4B5C6D7E8F9012345678", "B1B2C3D4E5F60718293A4B5C6D7E8F9012345678", false)]
        [InlineData(null, "A1B2C3D4E5F60718293A4B5C6D7E8F9012345678", false)]
        public void ValidCertificates_ComparesTheThumbprintIgnoringCaseAndSeparators(string thumbprint, string pinned, bool expected)
        {
            Assert.Equal(expected, Vimeo.IsPinned(thumbprint, new[] { "0000", null, pinned }));
        }

        [Fact]
        public void AcceptHeader_FollowsTheApiVersion()
        {
            var properties = new VimeoProperties { ApiVersion = "3.5" };

            Assert.Equal("application/vnd.vimeo.*+json;version=3.5", properties.AcceptHeader);
        }

        [Fact]
        public void Request_SendsTheBearerTokenAndTheAcceptHeader()
        {
            var client = new FakeVimeo(accessToken: "my-token");

            client.Me.GetTheUser();

            var request = client.Handler.Last;
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("https://api.vimeo.com/me", request.Uri.GetLeftPart(UriPartial.Path));
            Assert.Equal("Bearer my-token", request.Authorization);
            Assert.Contains("application/vnd.vimeo.*+json;version=3.4", request.Accept.Replace(" ", string.Empty));
        }

        [Fact]
        public void Request_UsesTheConfiguredApiVersion()
        {
            var client = new FakeVimeo(apiVersion: "3.5");

            client.Me.GetTheUser();

            Assert.Contains("version=3.5", client.Handler.Last.Accept);
        }

        [Fact]
        public void Request_WithoutAccessToken_IsNotSent()
        {
            var client = new FakeVimeo(accessToken: string.Empty);

            var result = client.Me.GetTheUser();

            Assert.Empty(client.Handler.Requests);
            Assert.False(result.IsSuccessStatusCode);
            var exception = Assert.IsType<VimeoMissingAccessTokenException>(result.Exception);
            Assert.IsAssignableFrom<ArgumentNullException>(exception); // the exception of the previous versions
            Assert.Equal("AccessToken", exception.ParamName);
        }

        [Fact]
        public void Sections_AreAvailableFromTheClient()
        {
            var client = new FakeVimeo();

            Assert.NotNull(client.Me);
            Assert.NotNull(client.Users);
            Assert.NotNull(client.Videos);
            Assert.NotNull(client.Channels);
            Assert.NotNull(client.Categories);
            Assert.NotNull(client.Live);
            Assert.NotNull(client.Analytics);
            Assert.NotNull(client.Webhooks);
            Assert.NotNull(client.Teams);
            Assert.NotNull(client.Payments);
            Assert.NotNull(client.Search);
            Assert.NotNull(client.Files);
            Assert.Same(client, client.Webhooks.Vimeo);
            Assert.Same(client.Properties, client.Teams.Properties);
        }

        [Fact]
        public void Get_CallsTheGivenUri()
        {
            var client = new FakeVimeo();

            client.Get<Mafesoft.VimeoClient.Model.User>("/users/123");

            Assert.Equal("/users/123", client.Handler.Last.Path);
        }
    }
}
