using PropertyService.Domain.Entities;

namespace PropertyService.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string Generate(Propriedade property);
    }
}
