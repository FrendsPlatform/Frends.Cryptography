using System.ComponentModel;

namespace Frends.Cryptography.GenerateHash.Definitions;

/// <summary>
/// Options parameters.
/// </summary>
public class Options
{
    /// <summary>
    /// Throw an exception if the task fails.
    /// If set to false, the task returns an error result instead.
    /// </summary>
    /// <example>true</example>
    [DefaultValue(true)]
    public bool ThrowErrorOnFailure { get; set; }

    /// <summary>
    /// Custom error message to use when an error occurs.
    /// Leave empty to use the original exception message.
    /// </summary>
    /// <example>GenerateHash encountered an error while hashing the input string.</example>
    [DefaultValue("")]
    public string ErrorMessageOnFailure { get; set; }
}
