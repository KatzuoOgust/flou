namespace Flou;

/// <summary>
/// Concrete implementation of <see cref="IState"/>.
/// </summary>
public class State : IState
{
	public Id<IState> Id { get; }
	public string? DisplayName { get; }
	public bool IsFinal { get; }
	public IStateHandler? Handler { get; }

	public State(Id<IState> id, string? displayName = null, bool isFinal = false, IStateHandler? handler = null)
	{
		Id = id;
		DisplayName = displayName ?? id.Value;
		IsFinal = isFinal;
		Handler = handler;
	}
}
