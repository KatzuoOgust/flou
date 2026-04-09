namespace Flou;

/// <summary>
/// A functional implementation of <see cref="IStateHandler"/> that wraps a delegate.
/// </summary>
public class FuncStateHandler : IStateHandler
{
	private readonly Func<StateMachineContext, CancellationToken, Task> _handler;

	public FuncStateHandler(Func<StateMachineContext, CancellationToken, Task> handler)
	{
		_handler = handler ?? throw new ArgumentNullException(nameof(handler));
	}

	public Task ExecuteAsync(StateMachineContext context, CancellationToken ct = default)
	{
		return _handler(context, ct);
	}
}
