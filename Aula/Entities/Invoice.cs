namespace Aula.Entities
{
    public class Invoice
    {
        public int Id { get; set; }
        public int CardId { get; set; }
        public string ReferenceMonth { get; set; }
        public decimal TotalValue { get; set; }
        public string Status { get; set; }
    }
}