using DataCollector.Server.Constants;
using Microsoft.AspNetCore.Mvc;

namespace DataCollector.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CitiesController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IReadOnlyList<string>> Get()
        {
            return Ok(CityCatalog.Cities.Select(c => c.Name).ToList());
        }
    }
}
