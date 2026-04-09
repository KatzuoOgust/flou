namespace Flou;

/// <summary>
/// Executes work while the state machine occupies a particular state.
/// </summary>
public interface IStateHandler
{
	Task ExecuteAsync(StateMachineContext context, CancellationToken ct = default);
}
