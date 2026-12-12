namespace Aula.Entities
{
    public class Card
    {
        public int Id { get; set; }
        public int AccountPaymentId { get; set; }
        public string Name { get; set; }
        public decimal Limit { get; set; }
        public int ClosingDay { get; set; }
        public int DueDay { get; set; }
    }
}

