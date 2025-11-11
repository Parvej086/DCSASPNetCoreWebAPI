using ExamManagementAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static ExamManagementAPI.DTOs.SubmissionDTOs;

namespace ExamManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubmissionController : ControllerBase
    {
        private readonly ISubmissionService _submissionService;
        public SubmissionController(ISubmissionService submissionService) => _submissionService = submissionService;

        [HttpPost]
        public async Task<IActionResult> SubmitForm([FromBody] CreateSubmissionDTO dto)
        {
            int userId = 1; // Hardcoded, in real use get from JWT claims
            var submission = await _submissionService.SubmitFormAsync(dto, userId);
            return Ok(submission);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserSubmissions(int userId) => Ok(await _submissionService.GetUserSubmissionsAsync(userId));

        [HttpGet("form/{formId}")]
        public async Task<IActionResult> GetFormSubmissions(int formId) => Ok(await _submissionService.GetFormSubmissionsAsync(formId));
    
    }
}
