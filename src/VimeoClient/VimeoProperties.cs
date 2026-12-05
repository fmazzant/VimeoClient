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
    using System.Collections.Generic;

    /// <summary>
    /// The credentials and the settings of a <see cref="Vimeo"/> client: the access token, the credentials of the
    /// Vimeo API app, the end point, the Vimeo API version and the certificate validation.
    /// </summary>
    public class VimeoProperties
    {
        /// <summary>
        /// The client identifier of the Vimeo API app (https://developer.vimeo.com/apps).
        /// Used by the authentication methods (client credentials and authorization code grants).
        /// </summary>
        public string ClientId { get; set; }
            = string.Empty;

        /// <summary>
        /// The client secret of the Vimeo API app (https://developer.vimeo.com/apps).
        /// Used by the authentication methods (client credentials and authorization code grants).
        /// </summary>
        public string ClientSecret { get; set; }
         = string.Empty;

        /// <summary>
        /// The access token sent as Bearer token on each request.
        /// When it is empty the authenticated requests are not sent and their result has a <see cref="VimeoMissingAccessTokenException"/>
        /// (an <see cref="System.ArgumentNullException"/>).
        /// </summary>
        public string AccessToken { get; set; }
            = string.Empty;

        /// <summary>
        /// The SHA-1 thumbprints of the trusted server certificates of <see cref="EndPoint"/> (certificate pinning).
        /// Empty: the standard TLS validation is used.
        /// Set: the certificate must be valid and its thumbprint must be in the list.
        /// </summary>
        /// <remarks>
        /// <para>
        /// The thumbprint is the one of <see cref="System.Security.Cryptography.X509Certificates.X509Certificate.GetCertHashString()"/>:
        /// the SHA-1 hash of the server (leaf) certificate as 40 hexadecimal characters, for example
        /// <c>"A1B2C3D4E5F60718293A4B5C6D7E8F9012345678"</c>. The comparison ignores the case and the <c>:</c>, space and
        /// <c>-</c> separators, so the fingerprint printed by OpenSSL or by a browser can be pasted as it is.
        /// </para>
        /// <para>
        /// To read it: <c>openssl s_client -connect api.vimeo.com:443 -servername api.vimeo.com &lt; /dev/null | openssl x509 -noout -fingerprint -sha1</c>.
        /// Vimeo renews its certificates: when the certificate changes and the new thumbprint is not in the list, every
        /// request fails. Add the new thumbprint before the change, or leave the list empty.
        /// </para>
        /// </remarks>
        public List<string> ValidCertificates { get; set; }
            = new List<string>();

        /// <summary>
        /// The Vimeo API end point, https://api.vimeo.com by default.
        /// </summary>
        public string EndPoint { get; set; }
            = "https://api.vimeo.com";

        /// <summary>
        /// The default Vimeo API version supported by this library
        /// </summary>
        public const string DefaultApiVersion = "3.4";

        /// <summary>
        /// The Vimeo API version requested by the Accept header.
        /// https://developer.vimeo.com/api/guides/start#versioning
        /// </summary>
        public string ApiVersion { get; set; }
            = DefaultApiVersion;

        /// <summary>
        /// The Accept header sent on each request: application/vnd.vimeo.*+json;version={ApiVersion}
        /// </summary>
        public string AcceptHeader => $"application/vnd.vimeo.*+json;version={ApiVersion}";

        /// <summary>
        /// Skips the validation of the server certificate (and <see cref="ValidCertificates"/>): any certificate is
        /// accepted, also an expired or self-signed one. Use it only in development, for example behind a debugging proxy.
        /// False by default.
        /// </summary>
        public bool SkipCertificateValidation { get; set; }
            = false;

        /// <summary>
        /// The old name of <see cref="SkipCertificateValidation"/>: setting it sets <see cref="SkipCertificateValidation"/>.
        /// </summary>
        [System.Obsolete("Use SkipCertificateValidation: Debug skips the validation of the server certificate.")]
        public bool Debug
        {
            get => SkipCertificateValidation;
            set => SkipCertificateValidation = value;
        }

        /// <summary>
        /// How many times a request is sent again after a transient error: 429 Too Many Requests, 408, 500, 502, 503,
        /// 504, a network error or a timeout. 0 (the default) turns the retry off.
        /// The delay doubles at every attempt, starting from <see cref="RetryDelay"/> (with jitter); the Retry-After header
        /// of the response is honored (up to 30 seconds). See <see cref="VimeoRateLimit"/> for the rate limit headers.
        /// </summary>
        public int MaxRetries { get; set; }
            = 0;

        /// <summary>
        /// The delay before the first retry; it doubles at every retry. 1 second by default.
        /// </summary>
        public System.TimeSpan RetryDelay { get; set; }
            = System.TimeSpan.FromSeconds(1);

        /// <summary>
        /// Whether POST and PATCH requests are retried too. False by default: a POST or a PATCH that reached Vimeo before
        /// the error (for example creating a video) would be executed twice. GET, HEAD, PUT and DELETE are always retried.
        /// </summary>
        public bool RetryNonIdempotentMethods { get; set; }
            = false;
    }
}
