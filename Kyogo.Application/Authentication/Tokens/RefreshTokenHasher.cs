using System.Security.Cryptography;
using System.Text;

namespace Kyogo.Application.Authentication.Tokens;

public static class RefreshTokenHasher
{
    public static byte[] Hash(string rawToken) 
        => SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
}