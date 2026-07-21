using Business.Abstract;
using Entities.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceRequestsController : ControllerBase
    {
        private readonly IServiceRequestService _serviceRequestService;

        public ServiceRequestsController(IServiceRequestService _serviceRequestService)
        {
            this._serviceRequestService = _serviceRequestService;
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            var result = _serviceRequestService.GetAll();
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("getbyid")]
        public IActionResult GetById(int id)
        {
            var result = _serviceRequestService.GetById(id);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("getbystatus")]
        public IActionResult GetByStatus(string status)
        {
            var result = _serviceRequestService.GetByStatus(status);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("add")]
        public IActionResult Add(ServiceRequest serviceRequest)
        {
            var result = _serviceRequestService.Add(serviceRequest);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("update")]
        public IActionResult Update(ServiceRequest serviceRequest)
        {
            var result = _serviceRequestService.Update(serviceRequest);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("delete")]
        public IActionResult Delete(ServiceRequest serviceRequest)
        {
            var result = _serviceRequestService.Delete(serviceRequest);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}