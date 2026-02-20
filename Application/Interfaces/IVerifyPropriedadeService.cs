using PropertyService.Domain.Entities;

namespace PropertyService.Application.Interfaces
{
    public interface IVerifyPropriedadeService
    {
        Task<Propriedade?> GetByProdutorENomeAsync(Guid produtorId, string nome);
    }
}
