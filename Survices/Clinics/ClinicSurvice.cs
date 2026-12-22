using AutoMapper;
using ClinicMangement.DTOs.Clinic;
using ClinicMangement.Entities;
using ClinicMangement.Repos.Interfaces;

namespace ClinicMangement.Survices.Clinics
{
    public class ClinicSurvice : IClinicSurvice
    {
        private readonly IGenericRepo<Clinic> repo;
        private readonly IMapper mapper;

        public ClinicSurvice(IGenericRepo<Clinic> repo, IMapper mapper)
        {
            this.repo = repo;
            this.mapper = mapper;
        }
        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatDTO DTO)
        {
            var clinic = await repo.GetByIdAsync(id);

            if (clinic == null) return false;

            clinic.IsActive = DTO.IsActive;
            return await repo.UpdateAsync(clinic) > 0;
        }

        public async Task<ClinicDTO> CreateAsync(CreateClinicDTO DTO)
        {
            var clinic = mapper.Map<Clinic>(DTO);
            await repo.AddAsync(clinic);
            return mapper.Map<ClinicDTO>(clinic);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var clinic = await repo.GetByIdAsync(id);
            if (clinic == null) return false;

            return await repo.DeleteAsync(clinic) > 0;
        }

        public async Task<IEnumerable<ClinicDTO>> GetAllAsync()
        {
            var clinics = await repo.GetAllAsync();
            return mapper.Map<IEnumerable<ClinicDTO>>(clinics);
        }

        public async Task<ClinicDTO?> GetByIdAsync(int id)
        {
            var clinic = await repo.GetByIdAsync(id);
            return mapper.Map<ClinicDTO>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDTO DTO)
        {
            var clinic = await repo.GetByIdAsync(id);
            if (clinic == null) return false;

            mapper.Map(DTO, clinic);

            return await repo.UpdateAsync(clinic) > 0;
        }
    }
}
