using firstProject.Models;
using MediatR;

namespace firstProject.Features.Tasks.GetTaskById
{
    public record GetTaskByIdQuery(int Id) : IRequest<Todo?>;
    
}
