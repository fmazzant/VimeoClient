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
///

namespace Mafesoft.VimeoClient
{
    using Mafesoft.RestClient;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http.Headers;
    using System.Net.Security;
    using System.Text;
    using Mafesoft.VimeoClient.Body;
    using Mafesoft.VimeoClient.Common;
    using Mafesoft.VimeoClient.Model;

    /// <summary>
    /// Provides a set of methods for connecting to Vimeo REST webapi.
    /// Build something great. Vimeo's API supports flexible, high-quality video integration with your custom apps.
    /// Version Vimeo API: 3.4
    /// https://developer.vimeo.com/api/guides/start#versioning
    /// </summary>
    public partial class Vimeo
    {
        /// <summary>
        /// Properites
        /// </summary>
        public VimeoProperties Properties { get; private set; }

        /// <summary>
        /// Creates an instance
        /// </summary>
        public Vimeo()
            : this(new VimeoProperties { })
        {
        }

        /// <summary>
        /// Creates an instance with auth information to access private or public information
        /// </summary>
        /// <param name="clientId">The client identifier of the Vimeo API app.</param>
        /// <param name="clientSecret">The client secret of the Vimeo API app.</param>
        /// <param name="accessToken">The access token sent as Bearer token on each request.</param>
        /// <param name="validCertificates">The hashes of the trusted certificates (pinning); empty for the standard TLS validation.</param>
        public Vimeo(string clientId, string clientSecret, string accessToken, List<string> validCertificates)
            : this(new VimeoProperties
            {
                ClientId = clientId,
                ClientSecret = clientSecret,
                AccessToken = accessToken,
                ValidCertificates = validCertificates
            })
        {

        }

        /// <summary>
        /// Creates an instance with Vimeo Properties
        /// </summary>
        /// <param name="properties">The credentials and the settings of the client.</param>
        public Vimeo(VimeoProperties properties)

        {
            Properties = properties;
        }

        /// <summary>
        /// Vimeo End Point root
        /// </summary>
        /// <returns>The request builder for the Vimeo end point, with the Accept header and the certificate validation.</returns>
        protected virtual RestBuilder Root() => ApplyRetry(Rest
            .Build()
            .Url(new Uri(Properties.EndPoint))
            .Header((headers) =>
            {
                // Vimeo selects the API version by the Accept header
                headers.Remove("Accept");
                headers.TryAddWithoutValidation("Accept", Properties.AcceptHeader);
            })
            .CertificateValidation((sender, cert, chain, errors) =>
            {
                if (Properties.SkipCertificateValidation)
                {
                    return true;
                }

                var noErrors = errors == SslPolicyErrors.None;

                // Without pinned certificates the standard validation is used
                if (Properties.ValidCertificates == null || Properties.ValidCertificates.Count == 0)
                {
                    return noErrors;
                }

                return noErrors && IsPinned(cert?.GetCertHashString(), Properties.ValidCertificates);
            }));

        /// <summary>
        /// Whether the thumbprint is in the list, ignoring the case and the ':', ' ' and '-' separators.
        /// </summary>
        internal static bool IsPinned(string? thumbprint, IEnumerable<string?> validCertificates)
        {
            if (string.IsNullOrEmpty(thumbprint))
            {
                return false;
            }

            var normalized = NormalizeThumbprint(thumbprint!);
            return validCertificates.Any(valid => valid != null
                && string.Equals(NormalizeThumbprint(valid), normalized, StringComparison.OrdinalIgnoreCase));
        }

        private static string NormalizeThumbprint(string value) =>
            new string(value.Where(c => c != ':' && c != ' ' && c != '-').ToArray()).Trim();

        private static readonly Lazy<System.Net.Http.HttpClient> SharedUploadHttpClient = new Lazy<System.Net.Http.HttpClient>(
            () => new System.Net.Http.HttpClient { Timeout = TimeSpan.FromMinutes(30) });

        /// <summary>
        /// The HttpClient of the tus uploads (<see cref="VimeoVideos.UploadAsync(System.IO.Stream, Body.Video.VideoUploadParameters, IProgress{long}, System.Threading.CancellationToken)"/>):
        /// the chunks go to the upload link of the video, on the Vimeo upload servers, with a raw body that the request
        /// builder of the API does not send. The standard TLS validation applies (not <see cref="VimeoProperties.ValidCertificates"/>,
        /// which pins the certificates of the API end point). One shared instance, with a timeout of 30 minutes per chunk.
        /// </summary>
        protected internal virtual System.Net.Http.HttpClient UploadHttpClient => SharedUploadHttpClient.Value;

        /// <summary>
        /// Retries the transient errors (429, 408, 5xx, network errors, timeouts) when <see cref="VimeoProperties.MaxRetries"/>
        /// is greater than 0, with exponential backoff from <see cref="VimeoProperties.RetryDelay"/> and the Retry-After header.
        /// </summary>
        private RestBuilder ApplyRetry(RestBuilder builder) => Properties.MaxRetries > 0
            ? builder.Retry(Properties.MaxRetries, Properties.RetryDelay, Properties.RetryNonIdempotentMethods)
            : builder;

        /// <summary>
        /// Vimeo End Point root with Bearer authentication
        /// </summary>
        /// <returns>The request builder for the Vimeo end point, authenticated with the access token.</returns>
        public virtual RestBuilder RootAuthorization() => Root()
            .EnableGZipCompression() //gzip
            .Authentication(() =>
            {
                if (string.IsNullOrEmpty(Properties.AccessToken))
                {
                    throw new ArgumentNullException("AccessToken is empty or null. Call the client credentials grant or the authorization code grant to get the access token");
                }

                return new AuthenticationHeaderValue("Bearer", Properties.AccessToken);
            });

        /// <summary>
        /// Using the client credentials grant. Access only public information.
        /// </summary>
        /// <param name="clientId">The client identifier of the Vimeo API app.</param>
        /// <param name="clientSecret">The client secret of the Vimeo API app.</param>
        /// <returns>The access token with the public scope.</returns>
        public virtual RestResult<AccessTokenResponse> GetAccessToken(string clientId, string clientSecret) => Root()
            .Authentication(() => new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.ASCII.GetBytes($"{clientId}:{clientSecret}"))))
            .Command("/oauth/authorize/client")
            .Payload(new AccessTokenPayload
            {
                grant_type = "client_credentials",
                scope = "public"
            })
            .Post<AccessTokenResponse>();

        /// <summary>
        /// Using the authorization code grant - STEP 1. Access public and private information.
        /// </summary>
        /// <param name="response_type">The response type: code.</param>
        /// <param name="client_id">The client identifier of the Vimeo API app.</param>
        /// <param name="redirect_uri">The redirect URI of the Vimeo API app.</param>
        /// <param name="state">A unique value that the redirect URI receives back, to check the request.</param>
        /// <param name="scopes">The requested scopes (see <see cref="VimeoScope"/>); null requests the public scope.</param>
        /// <returns>The response of the authorization page.</returns>
        public virtual RestResult<string> GetAccessToken(string response_type, string client_id, string redirect_uri, string state, string[] scopes) => Root()
            .Command("/oauth/authorize")
            .Parameter("response_type", response_type)
            .Parameter("client_id", client_id)
            .Parameter("redirect_uri", redirect_uri)
            .Parameter("state", state)
            .Parameter("scope", scopes == null ? VimeoScope.PUBLIC : string.Join(" ", scopes))
            .OnStart((e) => Console.WriteLine(e.Url))
            .Get();

        /// <summary>
        /// Using the authorization code grant - STEP 2. Access public and private information.
        /// </summary>
        /// <param name="authenticationCode">The authorization code received on the redirect URI.</param>
        /// <param name="requestUri">The redirect URI used in step 1.</param>
        /// <returns>The access token.</returns>
        public virtual RestResult<AccessTokenResponse> PostAccessToken(string authenticationCode, string requestUri) => Root()
            .Authentication(() => new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.ASCII.GetBytes($"{Properties.ClientId}:{Properties.ClientSecret}"))))
            .Command("/oauth/access_token")
            .Payload(new PostAccessTokenBody
            {
                grant_type = "authorization_code",
                code = authenticationCode,
                redirect_uri = requestUri
            }).Post<AccessTokenResponse>();

        /// <summary>
        /// Tutotial is Public scope
        /// </summary>
        /// <returns>The tutorial message: it checks that the access token works.</returns>
        public virtual RestResult<Tutorial> Tutorial() => RootAuthorization()
          .Command("/tutorial")
          .Get<Tutorial>();

        /// <summary>
        /// Me Information
        /// </summary>
        public virtual VimeoMe Me => new VimeoMe(this);

        /// <summary>
        /// Users Information
        /// </summary>
        public virtual VimeoUsers Users => new VimeoUsers(this);

        /// <summary>
        /// API Information
        /// </summary>
        public virtual VimeoAPIInformation APIInformation => new VimeoAPIInformation(this);

        /// <summary>
        /// Analytics (Enterprise plan)
        /// </summary>
        public virtual VimeoAnalytics Analytics => new VimeoAnalytics(this);

        /// <summary>
        /// API app webhooks
        /// </summary>
        public virtual VimeoWebhooks Webhooks => new VimeoWebhooks(this);

        /// <summary>
        /// Hosted files
        /// </summary>
        public virtual VimeoFiles Files => new VimeoFiles(this);

        /// <summary>
        /// Payment methods, subscriptions and subscription plans
        /// </summary>
        public virtual VimeoPayments Payments => new VimeoPayments(this);

        /// <summary>
        /// Federated search
        /// </summary>
        public virtual VimeoSearch Search => new VimeoSearch(this);

        /// <summary>
        /// Teams: roles, memberships and custom metadata fields
        /// </summary>
        public virtual VimeoTeams Teams => new VimeoTeams(this);

        /// <summary>
        /// Authentication Extras
        /// </summary>
        public virtual VimeoAuthenticationExtras AuthenticationExtras => new VimeoAuthenticationExtras(this);

        /// <summary>
        /// Categories on Vimeo are sets of videos for particular genres (like comedy) or other characteristics (like being experimental). 
        /// All the videos in these sets have been hand-chosen by Vimeo staff, but you can bring your videos to our attention 
        /// by recommending them for up to two main categories and one subcategory. 
        /// See our Help Center for more details.
        /// </summary>
        public virtual VimeoCategories Categories => new VimeoCategories(this);

        /// <summary>
        /// Use channels to organize videos by theme or some other grouping. 
        /// You can incorporate your own videos as well as videos from other Vimeo members on any channel that you create. 
        /// Vimeo Basic subscribers get one channel, while paid Vimeo members can have an unlimited number. 
        /// See our Help Center for more details.
        /// </summary>
        public virtual VimeoChannels Channels => new VimeoChannels(this);

        /// <summary>
        /// An embed preset is a reusable collection of settings for customizing the appearance and behavior of the embeddable Vimeo player. 
        /// This feature is available to Vimeo Pro, Business, and Premium members. 
        /// For more information, see our Help Center.
        /// </summary>
        public virtual VimeoEmbedPresets EmbedPresets => new VimeoEmbedPresets(this);

        /// <summary>
        /// Folders
        /// </summary>
        public virtual VimeoFolders Folders => new VimeoFolders(this);

        /// <summary>
        /// A group is a community within Vimeo for collaborating, sharing, and engaging with videos. Groups can be public, where anyone can join, or they can be private, where membership is by invitation only. 
        /// For more information, see our Help Center.
        /// </summary>
        public virtual VimeoGroups Groups => new VimeoGroups(this);

        /// <summary>
        /// A like is a video interaction where a Vimeo member indicates that they liked a video.
        /// </summary>
        public virtual VimeoLikes Likes => new VimeoLikes(this);

        /// <summary>
        /// Please note that Vimeo's live API is available only to Vimeo Enterprise customers. Learn more about Vimeo Enterprise.
        /// </summary>
        public virtual VimeoLive Live => new VimeoLive(this);

        /// <summary>
        /// On Demand
        /// </summary>
        public virtual VimeoOnDemand OnDemand => new VimeoOnDemand(this);

        /// <summary>
        /// Portfolios are customizable websites for showcasing videos. 
        /// Vimeo Pro, Business, and Premium subscribers have access to this feature. For more information, see our Help Center.
        /// </summary>
        public virtual VimeoPortfolios Portfolios => new VimeoPortfolios(this);

        /// <summary>
        /// A showcase (previously album) is a collection of videos for public or private sharing. 
        /// When developing for this feature, keep in mind that our endpoint syntax uses the original album nomenclature, although this is subject to change in the future. 
        /// For more information about showcases, see our Help Center.
        /// </summary>
        public virtual VimeoShowCases ShowCases => new VimeoShowCases(this);

        /// <summary>
        /// Tags are pieces of metadata for categorizing or labeling videos.
        /// </summary>
        public virtual VimeoTags Tags => new VimeoTags(this);

        /// <summary>
        /// Team Members
        /// </summary>
        public virtual VimeoTeamMembers TeamMembers => new VimeoTeamMembers(this);

        /// <summary>
        /// Videos
        /// </summary>
        public virtual VimeoVideos Videos => new VimeoVideos(this);

        /// <summary>
        /// The Watch Later queue contains all the videos that a Vimeo member has flagged to watch later.
        /// </summary>
        public virtual VimeoWatchLaterQueue WatchLaterQueue => new VimeoWatchLaterQueue(this);

        /// <summary>
        /// As you work with the Vimeo API, some common themes begin to emerge, with some common strategies for optimizing your success. 
        /// We've collected these here for your easy reference.
        /// </summary>
        public virtual VimeoCommonFormatsParameters CommonFormatsParameters => new VimeoCommonFormatsParameters(this);

        /// <summary>
        /// Invoke generic Get
        /// </summary>
        /// <typeparam name="T">Response's type</typeparam>
        /// <param name="uri">Uri to call</param>
        /// <returns>The response mapped to <typeparamref name="T"/>.</returns>
        public virtual RestResult<T> Get<T>(string uri) where T : new()
            => RootAuthorization().Command(uri).Get<T>();
    }
}