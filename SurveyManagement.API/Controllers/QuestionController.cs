// Controllers/QuestionController.cs
using Microsoft.AspNetCore.Mvc;
using SurveyManagement.Application.DTOS;
using SurveyManagement.Application.Services;
using System;
using System.Threading.Tasks;

namespace SurveyManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionController : ControllerBase
    {
        private readonly IQuestionService _service;

        public QuestionController(IQuestionService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var questions = await _service.GetAllAsync();
            return Ok(questions);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var question = await _service.GetByIdAsync(id);
           
            return Ok(question);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateQuestionDto dto)
        {
           
                var question = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = question!.QuestionId }, question);
            
           
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateQuestionDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
           
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
