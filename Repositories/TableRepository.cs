using Himmelbar.Models;

namespace Himmelbar.Repositories
{
    public class TableRepository
    {
        private readonly List<Table> tables = new();

        public TableRepository()
        {
            for (int i = 1; i <= 100; i++)
            {
                tables.Add(new Table
                {
                    Id = i,
                    TableNumber = i,
                    IsTerrace = i > 60,
                    IsActive = true
                });
            }
        }

        public List<Table> GetAll()
        {
            return tables;
        }

        public Table? GetById(int id)
        {
            return tables.FirstOrDefault(t => t.Id == id);
        }
    }
}