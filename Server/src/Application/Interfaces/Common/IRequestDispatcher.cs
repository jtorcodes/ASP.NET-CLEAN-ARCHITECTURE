namespace Server.Application.Interfaces;

public interface IRequestDispatcher
{
    Task<TResponse> Dispatch<TResponse>(IRequest<TResponse> request, CancellationToken token);
}
