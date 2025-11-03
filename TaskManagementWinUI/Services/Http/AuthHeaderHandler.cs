using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using TaskManagementWinUI.Services.Interfaces;

namespace TaskManagementWinUI.Services.Http
{
    // Automatically adds the JWT Authorization header to outgoing requests.
    public partial class AuthHeaderHandler(IAuthService authService) : DelegatingHandler
    {
        private readonly IAuthService _authService = authService;

        // Intercepts outgoing HTTP requests to add the Authorization header.
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = _authService.GetCurrentToken();
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return await base.SendAsync(request, cancellationToken);
        }
    }
}