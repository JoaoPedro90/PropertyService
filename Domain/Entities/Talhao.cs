namespace PropertyService.Domain.Entities
{
    public class Talhao
    {
        public Guid Id { get; set; }

        public Guid PropriedadeId { get; set; }
        public Propriedade Propriedade { get; set; } = default!;

        public string Nome { get; set; } = default!;
        public decimal AreaHa { get; set; }
        public string Cultura { get; set; } = default!;
    }
}
