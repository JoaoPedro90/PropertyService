namespace PropertyService.Application.DTOs
{
    // DTOs de request para o cadastro de propriedade + talhões
    public static class PropriedadeRequestDto
    {
        public record CreatePropriedadeRequest(
            Guid ProdutorId,
            string Nome,
            List<CreateTalhaoRequest> Talhoes
        );

        public record CreateTalhaoRequest(
            string Nome,
            decimal AreaHa,
            string Cultura
        );
    }
}
