namespace ExamManagementAPI.DTOs
{
    public class SubmissionDTOs
    {
        public record CreateSubmissionDTO(int FormId, string AnswersJson);
    }
}
