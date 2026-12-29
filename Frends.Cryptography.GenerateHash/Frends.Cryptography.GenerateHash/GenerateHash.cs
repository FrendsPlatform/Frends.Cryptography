using System;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Frends.Cryptography.GenerateHash.Definitions;
using Frends.Cryptography.GenerateHash.Helpers;

namespace Frends.Cryptography.GenerateHash;

/// <summary>
/// Cryptography operation task.
/// </summary>
public static class Cryptography
{
    /// <summary>
    /// Calculate hash from input using selected algorithm
    /// [Documentation](https://tasks.frends.com/tasks/frends-tasks/Frends.Cryptography.GenerateHash)
    /// </summary>
    /// <param name="input">Input parameters</param>
    /// <param name="options">Options parameters</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Object { bool Success, Error Error, string Hash }</returns>
    public static Result GenerateHash([PropertyTab] Input input, [PropertyTab] Options options, CancellationToken cancellationToken)
    {
        try
        {
            var inputBytes = Encoding.UTF8.GetBytes(input.InputString);
            byte[] bytes;

            if (input.HashFunction == Function.HMACSHA256 || input.HashFunction == Function.HMACSHA512)
            {
                var keyBytes = Encoding.UTF8.GetBytes(input.HashKey);
                using KeyedHashAlgorithm hmac = input.HashFunction switch
                {
                    Function.HMACSHA256 => new HMACSHA256(keyBytes),
                    Function.HMACSHA512 => new HMACSHA512(keyBytes),
                    _ => throw new ArgumentException($"Unsupported HMAC function: {input.HashFunction}"),
                };
                bytes = hmac.ComputeHash(inputBytes);
            }
            else
            {
                using HashAlgorithm hash = input.HashFunction switch
                {
                    Function.MD5 => MD5.Create(),
                    Function.SHA1 => SHA1.Create(),
                    Function.SHA256 => SHA256.Create(),
                    Function.SHA384 => SHA384.Create(),
                    Function.SHA512 => SHA512.Create(),
                    _ => throw new ArgumentException($"Unsupported hash function: {input.HashFunction}"),
                };
                bytes = hash.ComputeHash(inputBytes);
            }

            var sBuilder = new StringBuilder();
            bytes.ToList().ForEach(b => sBuilder.Append(b.ToString("x2")));

            return new Result { Success = true, Hash = sBuilder.ToString() };
        }
        catch (Exception ex)
        {
            return ex.Handle(options);
        }
    }
}
