using Business.Abstract;
using Entities.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KnowledgeBasesController : ControllerBase
    {
        private readonly IKnowledgeBaseService _knowledgeBaseService;

        public KnowledgeBasesController(IKnowledgeBaseService _knowledgeBaseService)
        {
            this._knowledgeBaseService = _knowledgeBaseService;
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            var result = _knowledgeBaseService.GetAll();
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("getbyid")]
        public IActionResult GetById(int id)
        {
            var result = _knowledgeBaseService.GetById(id);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("getbycategory")]
        public IActionResult GetByCategoryId(int categoryId)
        {
            var result = _knowledgeBaseService.GetByCategoryId(categoryId);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("add")]
        public IActionResult Add(KnowledgeBase knowledgeBase)
        {
            var result = _knowledgeBaseService.Add(knowledgeBase);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("update")]
        public IActionResult Update(KnowledgeBase knowledgeBase)
        {
            var result = _knowledgeBaseService.Update(knowledgeBase);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("delete")]
        public IActionResult Delete(KnowledgeBase knowledgeBase)
        {
            var result = _knowledgeBaseService.Delete(knowledgeBase);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}