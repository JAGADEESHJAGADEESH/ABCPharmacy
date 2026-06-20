using ABCPharmacy.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCPharmacy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicinesController : ControllerBase
    {
        private readonly IMedicineService _service;

        public MedicinesController(
            IMedicineService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(
                await _service.GetMedicinesAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var medicine = await _service.GetMedicineAsync(id);

            return Ok(medicine);
        }


    }
}
