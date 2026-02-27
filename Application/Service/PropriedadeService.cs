using Microsoft.EntityFrameworkCore;
using PropertyService.Application.DTOs;
using PropertyService.Application.Interfaces;
using PropertyService.Domain.Entities;
using PropertyService.Infrastructure.Data;
using Shared.Events;

namespace PropertyService.Application.Service
{
    public class PropriedadeService : IPropriedadeService
    {
        private readonly IVerifyPropriedadeService _verifyPropriedadeService;
        private readonly AppDbContext _context;
        private readonly ITalhaoEventsPublisher _publisher;

        public PropriedadeService(
            IVerifyPropriedadeService verifyPropriedadeService,
            AppDbContext context,
            ITalhaoEventsPublisher publisher)
        {
            _verifyPropriedadeService = verifyPropriedadeService;
            _context = context;
            _publisher = publisher;
        }

        public async Task<PropriedadeResponseDto> CreateAsync(PropriedadeRequestDto.CreatePropriedadeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Nome))
                throw new ArgumentException("Nome da propriedade é obrigatório.");

            if (request.Talhoes is null)
                throw new ArgumentException("A lista de talhões não pode ser nula.");

            var nomeNormalizado = request.Nome.Trim();

            var existente = await _verifyPropriedadeService.GetByProdutorENomeAsync(request.ProdutorId, nomeNormalizado);
            if (existente is not null)
                throw new InvalidOperationException("Já existe uma propriedade com esse nome para esse produtor.");

            // Validações simples de talhões
            foreach (var t in request.Talhoes)
            {
                if (string.IsNullOrWhiteSpace(t.Nome))
                    throw new ArgumentException("Nome do talhão é obrigatório.");

                if (t.AreaHa <= 0)
                    throw new ArgumentException("AreaHa do talhão deve ser maior que zero.");

                if (string.IsNullOrWhiteSpace(t.Cultura))
                    throw new ArgumentException("Cultura do talhão é obrigatória.");
            }

            var propriedade = new Propriedade
            {
                Id = Guid.NewGuid(),
                ProdutorId = request.ProdutorId,
                Nome = nomeNormalizado,
                Talhoes = request.Talhoes.Select(t => new Talhao
                {
                    Id = Guid.NewGuid(),
                    Nome = t.Nome.Trim(),
                    AreaHa = t.AreaHa,
                    Cultura = t.Cultura.Trim()
                }).ToList()
            };

            _context.Propriedades.Add(propriedade);
            await _context.SaveChangesAsync();

            // Publica um evento por talhão criado, para outros serviços (ex: SensorService) saberem quais talhões existem.
            foreach (var talhao in propriedade.Talhoes)
            {
                var evt = new TalhaoCreatedEvent(
                    TalhaoId: talhao.Id,
                    PropriedadeId: propriedade.Id,
                    ProdutorId: propriedade.ProdutorId,
                    NomeTalhao: talhao.Nome,
                    AreaHa: talhao.AreaHa,
                    Cultura: talhao.Cultura,
                    TimestampUtc: DateTime.UtcNow
                );

                await _publisher.PublishTalhaoCreatedAsync(evt);
            }

            return new PropriedadeResponseDto(
                Id: propriedade.Id,
                ProdutorId: propriedade.ProdutorId,
                Nome: propriedade.Nome,
                Talhoes: propriedade.Talhoes
                    .Select(x => new TalhaoResponseDto(x.Id, x.Nome, x.AreaHa, x.Cultura))
                    .ToList()
            );
        }
    }
}
