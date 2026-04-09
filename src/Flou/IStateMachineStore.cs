namespace Flou;

/// <summary>
/// Persists and loads <see cref="StateMachineContext"/> snapshots,
/// enabling distributed and lazy (resumable) execution.
/// </summary>
public interface IStateMachineStore
{
	/// <summary>
	/// Loads the context for the given instance ID,
	/// or <c>null</c> if no snapshot exists.
	/// </summary>
	public Task<StateMachineContext?> LoadAsync(string instanceId, CancellationToken ct = default);

	/// <summary>Persists the context snapshot.</summary>
	public Task SaveAsync(StateMachineContext context, CancellationToken ct = default);
}
