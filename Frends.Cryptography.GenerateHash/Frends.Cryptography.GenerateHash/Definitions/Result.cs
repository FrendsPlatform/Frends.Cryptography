namespace Frends.Cryptography.GenerateHash.Definitions;

/// <summary>
/// Return HashResult.
/// </summary>
public class Result
{
    /// <summary>
    /// Indicates whether the operation was successful.
    /// </summary>
    /// <example>true</example>
    public bool Success { get; internal set; }

    /// <summary>
    /// Error information when the operation fails and ThrowErrorOnFailure is false.
    /// </summary>
    /// <example>{ Message = "GenerateHash failed: input string cannot be null.", AdditionalInfo = "NullReferenceException" }</example>
    public Error Error { get; internal set; }

    /// <summary>
    /// HashResult.
    /// </summary>
    /// <example>8843d7f92416611de9ebb963fy4ce281v5932878</example>
    public string Hash { get; set; }
}
