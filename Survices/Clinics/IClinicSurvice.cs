using ClinicMangement.DTOs.Clinic;

namespace ClinicMangement.Survices.Clinics
{
    public interface IClinicSurvice
    {
        Task<IEnumerable<ClinicDTO>> GetAllAsync();
        Task<ClinicDTO?> GetByIdAsync(int id);
        Task<ClinicDTO> CreateAsync(CreateClinicDTO DTO);
        Task<bool> UpdateAsync(int id, UpdateClinicDTO DTO);
        Task<bool> ChangeStatusAsync(int id, UpdateClinicStatDTO DTO);
        Task<bool> DeleteAsync(int id);
    }
}
