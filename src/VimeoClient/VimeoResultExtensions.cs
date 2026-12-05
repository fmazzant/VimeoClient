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
    using Mafesoft.RestClient;
    using Mafesoft.VimeoClient.Model;
    using System;
    using System.Runtime.ExceptionServices;
    using System.Threading.Tasks;

    /// <summary>
    /// Typed errors for the results of the Vimeo API methods. The methods do not throw: they report the HTTP errors and the
    /// exceptions in the result. These extensions read the Vimeo error, or turn a failed result into an exception.
    /// <code>
    /// var video = client.Videos.GetSpecificVideo(videoId).EnsureVimeoSuccess().Content;
    /// var me = (await client.Me.GetTheUserAsync().EnsureVimeoSuccessAsync()).Content;
    /// </code>
    /// </summary>
    public static class VimeoResultExtensions
    {
        /// <summary>
        /// The error sent by Vimeo in the body of an HTTP error response (<c>error</c>, <c>developer_message</c>,
        /// <c>error_code</c>, <c>link</c>). Null when the request succeeded, when no response was received or when the
        /// body is not a Vimeo error.
        /// </summary>
        /// <param name="result">The result of a Vimeo API method.</param>
        /// <returns>The Vimeo error, or null.</returns>
        public static Error? GetVimeoError(this RestResult? result)
        {
            if (result?.Response == null || result.Response.IsSuccessStatusCode)
            {
                return null;
            }

            try
            {
                var error = result.ErrorAs<Error>();
                return error == null || (error.ErrorMessage == null && error.DeveloperMessage == null && error.ErrorCode == null && error.Link == null)
                    ? null
                    : error;
            }
            catch (Exception)
            {
                // Not JSON, or not a Vimeo error (for example an HTML page of a proxy)
                return null;
            }
        }

        /// <summary>
        /// Returns the result when the request succeeded, otherwise throws:
        /// <list type="bullet">
        /// <item><description><see cref="VimeoException"/> for an HTTP error status, with the status code and the Vimeo error;</description></item>
        /// <item><description>the exception of the result when there is no response or the response could not be read
        /// (<see cref="VimeoMissingAccessTokenException"/>, a network error, a timeout, a canceled request, ...).</description></item>
        /// </list>
        /// </summary>
        /// <typeparam name="TResult">The type of the result, for example <c>RestResult&lt;Video&gt;</c>.</typeparam>
        /// <param name="result">The result of a Vimeo API method.</param>
        /// <returns>The same result, when it succeeded.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="result"/> is null.</exception>
        /// <exception cref="VimeoException">Vimeo returned an HTTP error status.</exception>
        public static TResult EnsureVimeoSuccess<TResult>(this TResult result)
            where TResult : RestResult
        {
            if (result == null)
            {
                throw new ArgumentNullException(nameof(result));
            }

            if (result.IsSuccessStatusCode)
            {
                return result;
            }

            var response = result.Response;
            if (response != null && !response.IsSuccessStatusCode)
            {
                throw new VimeoException(response.StatusCode, result.GetVimeoError(), response.ReasonPhrase);
            }

            if (result.Exception != null)
            {
                ExceptionDispatchInfo.Capture(result.Exception).Throw();
            }

            if (result.IsCancellationRequested)
            {
                throw new OperationCanceledException();
            }

            throw new InvalidOperationException("The request to the Vimeo API failed without a response.");
        }

        /// <summary>
        /// Awaits the result of an asynchronous Vimeo API method and calls <see cref="EnsureVimeoSuccess{TResult}(TResult)"/>.
        /// </summary>
        /// <typeparam name="TResult">The type of the result, for example <c>RestResult&lt;Video&gt;</c>.</typeparam>
        /// <param name="task">The task of an asynchronous Vimeo API method.</param>
        /// <returns>The result, when it succeeded.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="task"/> is null.</exception>
        /// <exception cref="VimeoException">Vimeo returned an HTTP error status.</exception>
        public static async Task<TResult> EnsureVimeoSuccessAsync<TResult>(this Task<TResult> task)
            where TResult : RestResult
        {
            if (task == null)
            {
                throw new ArgumentNullException(nameof(task));
            }

            return (await task.ConfigureAwait(false)).EnsureVimeoSuccess();
        }
    }
}
