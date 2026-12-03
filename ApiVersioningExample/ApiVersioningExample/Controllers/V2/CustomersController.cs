using ApiVersioningExample.Models;
using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiVersioningExample.Controllers.V2
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersion("2.0")]
    public class CustomersController : ControllerBase
    {

        private readonly List<Customer> _customers;

        public CustomersController()
        {
            _customers = new List<Customer>()
            {
                new(){CustomerId= 1001 , Contactname = "John Rambo",City = "Londn"},
                new(){CustomerId= 1002 , Contactname = "Ethan Hunt",City = "Berlin"},
            };
        }

        [MapToApiVersion("2.0")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet]
        public ActionResult<List<Customer>> Get()
        {
            return Ok(_customers);
        }
    }
}
