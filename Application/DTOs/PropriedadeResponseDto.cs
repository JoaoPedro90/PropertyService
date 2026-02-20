namespace PropertyService.Application.DTOs
{
    public record PropriedadeResponseDto(
        Guid Id,
        Guid ProdutorId,
        string Nome,
        List<TalhaoResponseDto> Talhoes
    );

    public record TalhaoResponseDto(
        Guid Id,
        string Nome,
        decimal AreaHa,
        string Cultura
    );
}
