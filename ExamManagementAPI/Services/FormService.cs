using ExamManagementAPI.Models;
using ExamManagementAPI.Repositories;
using System.Text.Json;
using static ExamManagementAPI.DTOs.FormDTOs;

namespace ExamManagementAPI.Services
{
    public interface IFormService
    {
        Task<Form> CreateFormAsync(CreateFormDTO dto, int adminId);
        Task<IEnumerable<Form>> GetAllFormsAsync(bool onlyActive = true);
        Task<Form> GetFormByIdAsync(int id);
        Task<Form> UpdateFormAsync(int id, UpdateFormDTO dto);
        Task DeleteFormAsync(int id);
    }

    public class FormService : IFormService
    {
        private readonly IFormRepository _formRepo;

        public FormService(IFormRepository formRepo)
        {
            _formRepo = formRepo;
        }
        public async Task<Form> CreateFormAsync(CreateFormDTO dto, int adminId)
        {
            try
            {
                var form = new Form
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    FieldsJson = JsonSerializer.Serialize(dto.Fields), // serialize List<FormFieldDTO> to JSON string
                    IsActive = true,
                    CreatedBy = adminId
                };

                await _formRepo.AddAsync(form);
                await _formRepo.SaveChangesAsync();
                return form;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<Form>> GetAllFormsAsync(bool onlyActive = true)
        {
            return await _formRepo.GetAllAsync(onlyActive);
        }

        public async Task<Form> GetFormByIdAsync(int id)
        {
            var form = await _formRepo.GetByIdAsync(id);
            if (form == null) throw new Exception("Form not found");
            return form;
        }

        public async Task<Form> UpdateFormAsync(int id, UpdateFormDTO dto)
        {
            var form = await _formRepo.GetByIdAsync(id);
            if (form == null) throw new Exception("Form not found");

            form.Title = dto.Title;
            form.Description = dto.Description;
            form.FieldsJson = JsonSerializer.Serialize(dto.Fields);
            form.IsActive = dto.IsActive;

            await _formRepo.UpdateAsync(form);
            await _formRepo.SaveChangesAsync();
            return form;
        }

        public async Task DeleteFormAsync(int id)
        {
            try
            {
                await _formRepo.DeleteAsync(id);
                await _formRepo.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}
