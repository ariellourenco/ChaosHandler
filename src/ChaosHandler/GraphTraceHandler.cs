using System.Diagnostics;

namespace ChaosHandler
{
    public class GraphTraceHandler : DelegatingHandler
    {
        private DiagnosticSource _logger = new DiagnosticListener("Microsoft.Graph.GraphTraceHandler");

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Activity activity= null;

            if (_logger.IsEnabled("MicrosoftGraphCall"))
            {
                activity = new Activity("MicrosoftGraphCall");
                activity.AddTag("method", request.Method.ToString());
              
                _logger.StartActivity(activity, new { request });
            }
            
            var response = await base.SendAsync(request, cancellationToken);

            if (_logger.IsEnabled("MicrosoftGraphCall"))
            {
                activity.AddTag("statusCode", response.StatusCode.ToString());
                _logger.StopActivity(activity, new { response });
            }

            return response;
        }
    }
}