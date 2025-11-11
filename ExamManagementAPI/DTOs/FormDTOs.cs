namespace ExamManagementAPI.DTOs
{
    public class FormDTOs
    {
        public record CreateFormDTO(string Title, string Description, List<FormFieldDTO> Fields);
        public record UpdateFormDTO(string Title, string Description, List<FormFieldDTO> Fields, bool IsActive);
    }
}
