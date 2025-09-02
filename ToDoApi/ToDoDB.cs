//Data context
using Microsoft.EntityFrameworkCore;
namespace ToDoApi
{
    public class ToDoDB : DbContext
    {
        //create a constructor the accepts the db context option in order to make it Entity framework core db context
        public ToDoDB(DbContextOptions<ToDoDB> options): base(options) { }

        public DbSet<ToDoItem> Todos { get; set; }

    }
}
