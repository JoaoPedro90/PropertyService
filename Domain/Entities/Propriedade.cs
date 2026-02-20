namespace PropertyService.Domain.Entities
{
    public class Propriedade
    {
        public Guid Id { get; set; }

        // Identifica o produtor dono da propriedade (normalmente vem do JWT/claims)
        public Guid ProdutorId { get; set; }

        public string Nome { get; set; } = default!;

        public List<Talhao> Talhoes { get; set; } = new();
    }
}
