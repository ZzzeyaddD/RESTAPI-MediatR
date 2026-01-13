using firstProject.Data;
using firstProject.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace firstProject.Features.Tasks.GetAllTasks
{
    public class GetTasksQueryHandler : IRequestHandler<GetTasksQuery, List<Todo>>
    {
        private readonly AppDbContext _db;

        public GetTasksQueryHandler(AppDbContext db)
        {
            _db = db;
        }


        public async Task<List<Todo>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
        {
            return await _db.Todos.AsNoTracking().ToListAsync(cancellationToken);
        }
    }
}
