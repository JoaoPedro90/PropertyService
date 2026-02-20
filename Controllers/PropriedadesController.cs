using Microsoft.AspNetCore.Mvc;
using PropertyService.Application.DTOs;
using PropertyService.Application.Interfaces;

namespace PropertyService.Controllers
{
    [ApiController]
    [Route("api/propriedades")]
    public class PropriedadesController : ControllerBase
    {
        private readonly IPropriedadeService _propriedadeService;

        public PropriedadesController(IPropriedadeService propriedadeService)
        {
            _propriedadeService = propriedadeService;
        }

        // POST api/propriedades
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PropriedadeRequestDto.CreatePropriedadeRequest request)
        {
            var result = await _propriedadeService.CreateAsync(request);
            return CreatedAtAction(nameof(Create), new { id = result.Id }, result);
        }
    }
}
