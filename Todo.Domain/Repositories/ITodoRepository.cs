using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todo.Domain.Repositories
{
    public interface ITodoRepository : IRepository<Todo.Infrastructure.Todo>
    {
        Task<Todo.Infrastructure.Todo?> GetByIdAsync(int id);

        Task SaveChanges();
    }
}
