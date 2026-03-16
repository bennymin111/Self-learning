//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Options;
//using Microsoft.FeatureManagement;
//using TodoApp.WebAPI.Models;

//namespace TodoApp.WebAPI.Controllers
//{
//    [ApiController]
//    [Produces("application/json")]
//    [Route("v{version:apiVersion}/home")]
//    public class HomeController : ControllerBase
//    {
//        private readonly IFeatureManagerSnapshot _featureManagerSnapshot;
//        private readonly Feature _options;

//        public HomeController(
//            IFeatureManagerSnapshot featureManagerSnapshot,
//            IOptions<Feature> options)
//        {
//            _featureManagerSnapshot = featureManagerSnapshot ?? throw new ArgumentNullException(nameof(featureManagerSnapshot));
//            _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
//        }

//        [HttpGet("features")]
//        public async Task<IActionResult> GetFeatures()
//        {
//            var canAccessEndpoint = _options.AccessEndpoint;

//            var featureEnabled = await _featureManagerSnapshot.IsEnabledAsync("AccessEndpoint");

//            var response = new
//            {
//                AppSettingFlag = canAccessEndpoint,
//                FeatureFlag = featureEnabled
//            };

//            return Ok(response);
//        }
//    }
//}
