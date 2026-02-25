using EM.Contracts;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EM.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var employees = _service.GetEmployees();
            return Ok(employees);
        }

        [HttpPost]
        public IActionResult Post([FromBody] EmRequest request)
        {
            var result = _service.AddEmployee(request);
            return Ok(result);
        }
        [HttpGet("{id}")] 
        public IActionResult GetById(int id)
        {
            var result = _service.GetEmployeeById(id);

            if (result == null)
            {
                return NotFound($"Employee with ID {id} was not found."); 
            }

            return Ok(result); 
        }
    }
}