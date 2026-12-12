namespace Aula.Entities
{
    public class Budget
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CategoryId { get; set; }
        public string ReferenceMonth { get; set; }
        public decimal LimitValue { get; set; }
    }
}
