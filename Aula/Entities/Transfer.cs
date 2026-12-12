namespace Aula.Entities
{
    public class Transfer
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int SourceAccountId { get; set; }
        public int DestinationAccountId { get; set; }
        public decimal Value { get; set; }
        public DateTime Date { get; set; }
    }
}

