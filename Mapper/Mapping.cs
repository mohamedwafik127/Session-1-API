using AutoMapper;
using ClinicMangement.DTOs.Clinic;
using ClinicMangement.Entities;

namespace ClinicMangement.Mapper
{
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Clinic, ClinicDTO>();
            CreateMap<CreateClinicDTO, Clinic>();
            CreateMap<UpdateClinicDTO, Clinic>();
            CreateMap<UpdateClinicStatDTO, Clinic>();
        }
    }
}
