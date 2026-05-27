using System.Security.Cryptography;
using System.Text;

namespace DevOps.Microservice.Api.Security;

public static class CryptographicComparer
{
    public static bool FixedTimeEquals(string value, string expected)
    {
        var valueBytes = Encoding.UTF8.GetBytes(value);
        var expectedBytes = Encoding.UTF8.GetBytes(expected);

        return valueBytes.Length == expectedBytes.Length &&
               CryptographicOperations.FixedTimeEquals(valueBytes, expectedBytes);
    }
}
