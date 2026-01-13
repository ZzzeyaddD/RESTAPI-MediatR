using firstProject.Data;
using firstProject.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace firstProject.Features.Tasks.CreateTask
{
    public class CreateTaskHandler : IRequestHandler<CreateTask, int>
    {
        private readonly AppDbContext _db;

        public CreateTaskHandler(AppDbContext db)
        {
            _db = db;
        }
        
        public async Task<int> Handle(CreateTask request, CancellationToken cancellationToken)
        {
            var todo = new Todo { Title = request.Title, IsCompleted = request.IsCompleted };
            _db.Todos.Add(todo);
            await _db.SaveChangesAsync();

            return todo.Id;
        }
    }
}
