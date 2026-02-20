using Microsoft.EntityFrameworkCore;
using PropertyService.Application.Interfaces;
using PropertyService.Domain.Entities;
using PropertyService.Infrastructure.Data;

namespace PropertyService.Infrastructure.Services
{
    public class VerifyPropriedadeService : IVerifyPropriedadeService
    {
        private readonly AppDbContext _context;

        public VerifyPropriedadeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Propriedade?> GetByProdutorENomeAsync(Guid produtorId, string nome)
        {
            if (produtorId == Guid.Empty) return null;
            if (string.IsNullOrWhiteSpace(nome)) return null;

            var nomeNormalizado = nome.Trim();

            return await _context.Propriedades
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProdutorId == produtorId && p.Nome == nomeNormalizado);
        }
    }
}
