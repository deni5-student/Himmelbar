namespace Himmelbar.Models
{
    public class Table
    {
        public int Id { get; set; }
        public int TableNumber { get; set; }
        public bool IsTerrace { get; set; }
        public bool IsActive { get; set; } = true;
    }
}