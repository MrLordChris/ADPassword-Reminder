using System.Security.Cryptography;
using System.Text;

namespace ADPasswordReminder.Core;

/// <summary>Encrypts credentials with Windows DPAPI (machine scope).</summary>
public static class SecretProtector
{
    static readonly byte[] Entropy = Encoding.UTF8.GetBytes("ADPasswordReminder.v1");

    public static string Protect(string plain)
    {
        if (string.IsNullOrEmpty(plain)) return "";
        var data = ProtectedData.Protect(Encoding.UTF8.GetBytes(plain), Entropy, DataProtectionScope.LocalMachine);
        return Convert.ToBase64String(data);
    }

    public static string Unprotect(string protectedBase64)
    {
        if (string.IsNullOrEmpty(protectedBase64)) return "";
        try
        {
            var data = ProtectedData.Unprotect(Convert.FromBase64String(protectedBase64), Entropy, DataProtectionScope.LocalMachine);
            return Encoding.UTF8.GetString(data);
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException)
        {
            throw new InvalidOperationException(Localizer.T("err.decrypt"));
        }
    }
}
