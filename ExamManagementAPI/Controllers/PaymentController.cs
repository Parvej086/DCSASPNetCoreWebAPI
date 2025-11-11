using ExamManagementAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static ExamManagementAPI.DTOs.PaymentDTOs;

namespace ExamManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        public PaymentController(IPaymentService paymentService) => _paymentService = paymentService;

        [HttpPost]
        public async Task<IActionResult> MakePayment([FromBody] CreatePaymentDTO dto)
        {
            var payment = await _paymentService.CreatePaymentAsync(dto);
            return Ok(payment.SubmissionId);
        }

        [HttpGet("receipt/{paymentId}")]
        public async Task<IActionResult> DownloadReceipt(int paymentId)
        {
            var pdfBytes = await _paymentService.GenerateReceiptAsync(paymentId);

            // Return as downloadable PDF
            return File(pdfBytes, "application/pdf", $"Receipt_{paymentId}.pdf");
        }
    }
}
