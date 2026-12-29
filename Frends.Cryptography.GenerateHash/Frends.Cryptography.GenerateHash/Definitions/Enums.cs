namespace Frends.Cryptography.GenerateHash.Definitions;

/// <summary>
/// Enum for choosing HashAlgorithm type.
/// </summary>
public enum Function
{
    /// <summary>
    /// Legacy: MD5 is considered weak. Kept only for compatibility.
    /// </summary>
    MD5,

    /// <summary>
    /// Legacy: SHA1 is considered weak. Kept only for compatibility.
    /// </summary>
    SHA1,

#pragma warning disable CS1591 // self explanatory
    SHA256,
    SHA384,
    SHA512,
    HMACSHA256,
    HMACSHA512
#pragma warning restore CS1591 // self explanatory
}
