using ClinicMangement.DTOs.Clinic;
using ClinicMangement.Survices.Clinics;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClinicsController : ControllerBase
    {
        private readonly IClinicSurvice service;

        public ClinicsController(IClinicSurvice service) => this.service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var clinic = await service.GetByIdAsync(id);
            return clinic == null ? NotFound() : Ok(clinic);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateClinicDTO dto)
        {
            var clinic = await service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateClinicDTO dto) =>
            await service.UpdateAsync(id, dto) ? NoContent() : NotFound();

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> ChangeStatus(int id, UpdateClinicStatDTO dto) =>
            await service.ChangeStatusAsync(id, dto) ? NoContent() : NotFound();

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) =>
            await service.DeleteAsync(id) ? NoContent() : NotFound();
    }
}