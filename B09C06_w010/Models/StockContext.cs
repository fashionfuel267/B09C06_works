using Microsoft.EntityFrameworkCore;

namespace B09C06_w010.Models
{
    public class StockContext: DbContext
    {
        public StockContext(DbContextOptions<StockContext>op):base(op)
        {
            
        }
        public DbSet<Category> Categories { get; set; }

    }
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

}
