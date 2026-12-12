namespace Aula.Entities
{
    public class Goal
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public decimal TargetValue { get; set; }
        public decimal CurrentValue { get; set; }
        public DateTime Deadline { get; set; }
    }
}