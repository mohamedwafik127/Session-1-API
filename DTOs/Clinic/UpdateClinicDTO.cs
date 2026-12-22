namespace ClinicMangement.DTOs.Clinic
{
    public class UpdateClinicDTO
    {
        public string Name { get; set; } = null!;
        public string Specialty { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string Phone { get; set; } = null!;
    }
}
