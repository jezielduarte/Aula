namespace Aula.Entities
{
    public class Recurrence
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public int CategoryId { get; set; }
        public string Description { get; set; }
        public decimal Value { get; set; }
        public string Frequency { get; set; }
        public DateTime NextDate { get; set; }
    }
}
