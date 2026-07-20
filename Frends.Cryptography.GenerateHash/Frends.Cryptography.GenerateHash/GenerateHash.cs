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
            HashAlgorithm hash;
            var result = new Result();
            byte[] bytes;

            if (input.HashFunction == Function.HMACSHA256 || input.HashFunction == Function.HMACSHA512)
            {
                var p = KeyedHashAlgorithm.Create("System.Security.Cryptography." + input.HashFunction);
                p.Key = Encoding.UTF8.GetBytes(input.HashKey);
                hash = p;
            }
            else
                hash = HashAlgorithm.Create("System.Security.Cryptography." + input.HashFunction);

            bytes = hash.ComputeHash(Encoding.UTF8.GetBytes(input.InputString));

            var sBuilder = new StringBuilder();
            bytes.ToList().ForEach(b => sBuilder.Append(b.ToString("x2")));
            result.Hash = sBuilder.ToString();
            result.Success = true;
            return result;
        }
        catch (Exception ex)
        {
            return ex.Handle(options);
        }
    }
}