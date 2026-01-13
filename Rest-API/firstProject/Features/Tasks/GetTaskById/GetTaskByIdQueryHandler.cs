using firstProject.Data;
using firstProject.Models;
using MediatR;

namespace firstProject.Features.Tasks.GetTaskById
{
    public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, Todo?>
    {
        private readonly AppDbContext _db;

        public GetTaskByIdQueryHandler(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Todo?> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
        {
            var todo = await _db.Todos.FindAsync(request.Id);
            return todo;
        }

    }
}
