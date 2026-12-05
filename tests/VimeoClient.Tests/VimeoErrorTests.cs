namespace Mafesoft.VimeoClient.Tests
{
    using System;
    using System.Net;
    using System.Threading;
    using System.Threading.Tasks;
    using Mafesoft.VimeoClient.Tests.Infrastructure;

    /// <summary>
    /// Typed exceptions for the Vimeo errors (issue #22).
    /// </summary>
    public class VimeoErrorTests
    {
        private const string VideoPath = "/videos/1";
        private const string VimeoError = "{\"error\":\"The requested video couldn't be found.\",\"link\":null,\"developer_message\":\"The video was not found.\",\"error_code\":5000}";

        [Fact]
        public void GetVimeoError_ReadsTheErrorOfTheBody()
        {
            var client = new FakeVimeo();
            client.Handler.Respond(VideoPath, VimeoError, HttpStatusCode.NotFound);

            var error = client.Videos.GetSpecificVideo(1).GetVimeoError();

            Assert.NotNull(error);
            Assert.Equal("The requested video couldn't be found.", error.ErrorMessage);
            Assert.Equal("The video was not found.", error.DeveloperMessage);
            Assert.Equal(5000, error.ErrorCode);
        }

        [Fact]
        public void GetVimeoError_IsNullForASuccessOrABodyThatIsNotAVimeoError()
        {
            var client = new FakeVimeo();
            client.Handler.Respond(VideoPath, "{\"name\":\"Video 1\"}");
            client.Handler.Respond("/videos/2", "<html>Bad gateway</html>", HttpStatusCode.BadGateway);

            Assert.Null(client.Videos.GetSpecificVideo(1).GetVimeoError());
            Assert.Null(client.Videos.GetSpecificVideo(2).GetVimeoError());
        }

        [Fact]
        public void EnsureVimeoSuccess_ReturnsTheResultWhenItSucceeded()
        {
            var client = new FakeVimeo();
            client.Handler.Respond(VideoPath, "{\"name\":\"Video 1\"}");

            var result = client.Videos.GetSpecificVideo(1);

            Assert.Same(result, result.EnsureVimeoSuccess());
            Assert.Equal("Video 1", result.EnsureVimeoSuccess().Content.Name);
        }

        [Fact]
        public void EnsureVimeoSuccess_ThrowsAVimeoExceptionForAnHttpError()
        {
            var client = new FakeVimeo();
            client.Handler.Respond(VideoPath, VimeoError, HttpStatusCode.NotFound);

            var exception = Assert.Throws<VimeoException>(() => client.Videos.GetSpecificVideo(1).EnsureVimeoSuccess());

            Assert.Equal(HttpStatusCode.NotFound, exception.StatusCode);
            Assert.Equal(5000, exception.ErrorCode);
            Assert.Equal("The requested video couldn't be found.", exception.ErrorMessage);
            Assert.Equal("The video was not found.", exception.DeveloperMessage);
            Assert.Null(exception.Link);
            Assert.Contains("404", exception.Message);
            Assert.Contains("5000", exception.Message);
            Assert.Contains("The requested video couldn't be found.", exception.Message);
        }

        [Fact]
        public void EnsureVimeoSuccess_WithoutAVimeoErrorInTheBody_HasTheStatusCode()
        {
            var client = new FakeVimeo();
            client.Handler.Respond(VideoPath, "<html>Bad gateway</html>", HttpStatusCode.BadGateway);

            var exception = Assert.Throws<VimeoException>(() => client.Videos.GetSpecificVideo(1).EnsureVimeoSuccess());

            Assert.Equal(HttpStatusCode.BadGateway, exception.StatusCode);
            Assert.Null(exception.Error);
            Assert.Null(exception.ErrorCode);
            Assert.Contains("502", exception.Message);
        }

        [Fact]
        public void EnsureVimeoSuccess_WithoutAccessToken_ThrowsVimeoMissingAccessTokenException()
        {
            var client = new FakeVimeo(accessToken: string.Empty);

            var exception = Assert.Throws<VimeoMissingAccessTokenException>(() => client.Me.GetTheUser().EnsureVimeoSuccess());

            Assert.Equal("AccessToken", exception.ParamName);
            Assert.Contains("access token", exception.Message);
            Assert.Empty(client.Handler.Requests);
        }

        [Fact]
        public async Task EnsureVimeoSuccessAsync_ThrowsAVimeoExceptionForAnHttpError()
        {
            var client = new FakeVimeo();
            client.Handler.Respond(VideoPath, VimeoError, HttpStatusCode.NotFound);

            var exception = await Assert.ThrowsAsync<VimeoException>(() => client.Videos.GetSpecificVideoAsync(1).EnsureVimeoSuccessAsync());

            Assert.Equal(5000, exception.ErrorCode);
        }

        [Fact]
        public async Task EnsureVimeoSuccessAsync_ReturnsTheResultWhenItSucceeded()
        {
            var client = new FakeVimeo();
            client.Handler.Respond(VideoPath, "{\"name\":\"Video 1\"}");

            var result = await client.Videos.GetSpecificVideoAsync(1).EnsureVimeoSuccessAsync();

            Assert.Equal("Video 1", result.Content.Name);
        }

        [Fact]
        public async Task EnsureVimeoSuccessAsync_CanceledRequest_ThrowsOperationCanceledException()
        {
            var client = new FakeVimeo();
            client.Handler.Respond(VideoPath, "{\"name\":\"Video 1\"}");
            using var canceled = new CancellationTokenSource();
            canceled.Cancel();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => client.Videos.GetSpecificVideoAsync(1, cancellationToken: canceled.Token).EnsureVimeoSuccessAsync());
        }

        [Fact]
        public void EnsureVimeoSuccess_NullResult_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => ((Mafesoft.RestClient.RestResult)null).EnsureVimeoSuccess());
        }
    }
}
