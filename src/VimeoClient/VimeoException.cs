/// <summary>
/// 
/// The MIT License (MIT)
/// 
/// Copyright (c) 2020 Federico Mazzanti
/// 
/// Permission is hereby granted, free of charge, to any person
/// obtaining a copy of this software and associated documentation
/// files (the "Software"), to deal in the Software without
/// restriction, including without limitation the rights to use,
/// copy, modify, merge, publish, distribute, sublicense, and/or sell
/// copies of the Software, and to permit persons to whom the
/// Software is furnished to do so, subject to the following
/// conditions:
/// 
/// The above copyright notice and this permission notice shall be
/// included in all copies or substantial portions of the Software.
/// 
/// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
/// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES
/// OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
/// NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT
/// HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY,
/// WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING
/// FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR
/// OTHER DEALINGS IN THE SOFTWARE.
/// 
/// </summary>

namespace Mafesoft.VimeoClient
{
    using Mafesoft.VimeoClient.Model;
    using System;
    using System.Net;

    /// <summary>
    /// A request to the Vimeo API that failed with an HTTP error status: the status code and the error that Vimeo sent
    /// in the body (<c>error</c>, <c>developer_message</c>, <c>error_code</c>, <c>link</c>).
    /// Thrown by <see cref="VimeoResultExtensions.EnsureVimeoSuccess{TResult}(TResult)"/>: the API methods report the
    /// errors in their result and do not throw.
    /// </summary>
    public class VimeoException : Exception
    {
        /// <summary>
        /// Creates the exception for an HTTP error response.
        /// </summary>
        /// <param name="statusCode">The HTTP status code of the response.</param>
        /// <param name="error">The error sent by Vimeo in the body, or null when the body is not a Vimeo error.</param>
        /// <param name="reasonPhrase">The reason phrase of the response, used in the message.</param>
        public VimeoException(HttpStatusCode statusCode, Error? error, string? reasonPhrase = null)
            : base(CreateMessage(statusCode, error, reasonPhrase))
        {
            StatusCode = statusCode;
            Error = error;
        }

        /// <summary>
        /// The HTTP status code of the response, for example 404 or 429.
        /// </summary>
        public HttpStatusCode StatusCode { get; }

        /// <summary>
        /// The error sent by Vimeo in the body, or null when the body is not a Vimeo error.
        /// </summary>
        public Error? Error { get; }

        /// <summary>
        /// The error message for the users (<c>error</c>), or null.
        /// </summary>
        public string? ErrorMessage => Error?.ErrorMessage;

        /// <summary>
        /// The error message for the developers (<c>developer_message</c>), or null.
        /// </summary>
        public string? DeveloperMessage => Error?.DeveloperMessage;

        /// <summary>
        /// The Vimeo error code (<c>error_code</c>, https://developer.vimeo.com/api/guides/error-codes), or null.
        /// </summary>
        public int? ErrorCode => Error?.ErrorCode;

        /// <summary>
        /// A link to more information about the error (<c>link</c>), or null.
        /// </summary>
        public string? Link => Error?.Link;

        private static string CreateMessage(HttpStatusCode statusCode, Error? error, string? reasonPhrase)
        {
            var status = $"{(int)statusCode} {(string.IsNullOrEmpty(reasonPhrase) ? statusCode.ToString() : reasonPhrase)}";
            if (error == null)
            {
                return $"The Vimeo API returned {status}.";
            }

            var text = error.ErrorMessage ?? error.DeveloperMessage ?? string.Empty;
            var code = error.ErrorCode != null ? $" (error code {error.ErrorCode})" : string.Empty;
            var developer = error.DeveloperMessage != null && error.DeveloperMessage != text ? $" {error.DeveloperMessage}" : string.Empty;
            return $"The Vimeo API returned {status}{code}: {text}{developer}".TrimEnd(' ', ':');
        }
    }

    /// <summary>
    /// The access token is empty, so an authenticated request was not sent. Set <see cref="VimeoProperties.AccessToken"/>,
    /// or get a token with the client credentials grant or the authorization code grant.
    /// It derives from <see cref="ArgumentNullException"/>, the exception used before, so the existing handlers keep working.
    /// </summary>
    public class VimeoMissingAccessTokenException : ArgumentNullException
    {
        /// <summary>
        /// Creates the exception, with <see cref="ArgumentException.ParamName"/> set to <c>AccessToken</c>.
        /// </summary>
        public VimeoMissingAccessTokenException()
            : base(nameof(VimeoProperties.AccessToken),
                "The access token is empty: set VimeoProperties.AccessToken, or get one with the client credentials grant or the authorization code grant.")
        {
        }
    }
}
