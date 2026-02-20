using PropertyService.Application.DTOs;

namespace PropertyService.Application.Interfaces
{
    public interface IPropriedadeService
    {
        Task<PropriedadeResponseDto> CreateAsync(PropriedadeRequestDto.CreatePropriedadeRequest request);
    }
}
