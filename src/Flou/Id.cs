namespace Flou;

/// <summary>
/// A strongly-typed identifier wrapper for type-safe id handling.
/// </summary>
/// <typeparam name="T">The type this id is associated with.</typeparam>
public struct Id<T> : IEquatable<Id<T>>
{
	/// <summary>
	/// The string value of the identifier.
	/// </summary>
	public string Value { get; }

	/// <summary>
	/// Creates a new Id with the specified value.
	/// </summary>
	/// <param name="value">The string value of the identifier.</param>
	public Id(string value)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(value);
		Value = value;
	}

	/// <summary>
	/// Implicitly converts a string to an Id.
	/// </summary>
	public static implicit operator Id<T>(string value) => new(value);

	/// <summary>
	/// Implicitly converts an Id to a string.
	/// </summary>
	public static implicit operator string(Id<T> id) => id.Value;

	/// <summary>
	/// Returns the string representation of the Id.
	/// </summary>
	public override string ToString() => Value;

	/// <summary>
	/// Gets the hash code for this Id.
	/// </summary>
	public override int GetHashCode() => Value.GetHashCode();

	/// <summary>
	/// Determines whether two Ids are equal.
	/// </summary>
	public override bool Equals(object? obj) => obj is Id<T> other && Value == other.Value;

	/// <summary>
	/// Determines whether two Ids are equal.
	/// </summary>
	public bool Equals(Id<T> other) => Value == other.Value;

	/// <summary>
	/// Determines whether two Ids are not equal.
	/// </summary>
	public static bool operator !=(Id<T> left, Id<T> right) => !left.Equals(right);

	/// <summary>
	/// Determines whether two Ids are equal.
	/// </summary>
	public static bool operator ==(Id<T> left, Id<T> right) => left.Equals(right);
}
