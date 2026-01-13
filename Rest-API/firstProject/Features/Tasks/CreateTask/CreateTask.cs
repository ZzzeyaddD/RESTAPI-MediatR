using MediatR;

namespace firstProject.Features.Tasks.CreateTask
{
    public record CreateTask(String Title, Boolean IsCompleted) :  IRequest<int>;
    
}
