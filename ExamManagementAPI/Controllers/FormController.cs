using ExamManagementAPI.Helpers;
using ExamManagementAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static ExamManagementAPI.DTOs.FormDTOs;

namespace ExamManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FormController : ControllerBase
    {
        private readonly IFormService _formService;
        public FormController(IFormService formService) => _formService = formService;

        [HttpGet]
        public async Task<IActionResult> GetForms() => Ok(await _formService.GetAllFormsAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetForm(int id) => Ok(await _formService.GetFormByIdAsync(id));

        [HttpPost]
        //[AuthorizeRole("Admin")]
        public async Task<IActionResult> CreateForm([FromBody] CreateFormDTO dto)
        {
            int adminId = 1; // Hardcoded, in real use get from JWT claims
            var form = await _formService.CreateFormAsync(dto, adminId);
            return Ok(form);
        }

        [HttpPut("{id}")]
        //[AuthorizeRole("Admin")]
        public async Task<IActionResult> UpdateForm(int id, [FromBody] UpdateFormDTO dto)
        {
            var form = await _formService.UpdateFormAsync(id, dto);
            return Ok(form);
        }

        [HttpDelete("{id}")]
        //[AuthorizeRole("Admin")]
        public async Task<IActionResult> DeleteForm(int id)
        {
            await _formService.DeleteFormAsync(id);
            return NoContent();
        }
    }
}
