using MediatR;
using firstProject.Models;

namespace firstProject.Features.Tasks.GetAllTasks;

public record GetTasksQuery() : IRequest<List<Todo>>;
