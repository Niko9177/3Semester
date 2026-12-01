using System.Net.Http.Headers;

namespace JustTickIt.WebAppMVC.ServiceAccess
{
    public abstract class ServiceConnection
    {

        protected readonly HttpClient _httpEnabler;
        protected readonly IHttpContextAccessor _httpContextAccessor;

        public ServiceConnection(string? inBaseUrl, IHttpContextAccessor httpContextAccessor)
        {
            _httpEnabler = new HttpClient();
            _httpContextAccessor = httpContextAccessor;
            BaseUrl = inBaseUrl;
            UseUrl = BaseUrl;
        }

        public string? BaseUrl { get; init; }
        public string? UseUrl { get; set; }

        // Sætter Jwt-Token på Authorization headeren for HttpClient, hvis token findes i cookies
        protected void AddJwtHeader()
        {
           var token = _httpContextAccessor.HttpContext?.Request.Cookies["jwtToken"];

            if (!string.IsNullOrEmpty(token))
            {
                _httpEnabler.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

        }


        // Performs HTTP Get request
        public async Task<HttpResponseMessage?> CallServiceGetAsync()
        {
            AddJwtHeader(); // Ensure JWT token is included in the request header
            HttpResponseMessage? hrm = null;
            if (UseUrl != null)
            {
                hrm = await _httpEnabler.GetAsync(UseUrl);
            }
            return hrm;
        }

        // Performs HTTP Post request
        public async Task<HttpResponseMessage?> CallServicePostAsync(StringContent postJson)
        {
            AddJwtHeader(); // Ensure JWT token is included in the request header
            HttpResponseMessage? hrm = null;
            if (UseUrl != null)
            {
                hrm = await _httpEnabler.PostAsync(UseUrl, postJson);
            }
            return hrm;
        }

        // Vi har ikke brugt put eller delete i vores system dermed er de not implemented
        public Task<HttpResponseMessage?> CallServicePutAsync(StringContent postJson)
        {
            throw new NotImplementedException();
        }
        public Task<HttpResponseMessage?> CallServiceDeleteAsync()
        {
            throw new NotImplementedException();
        }
    }
}