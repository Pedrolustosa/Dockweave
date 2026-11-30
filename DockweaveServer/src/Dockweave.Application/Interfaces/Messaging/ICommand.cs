namespace Dockweave.Application.Interfaces.Messaging;

public interface ICommand<out TResult> : IRequest<TResult>;
