using System;
using System.IO;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

internal static class RememberedAccountTls
{
    internal static SslStream Wrap(Stream stream, string pin)
    {
        return pin == null ? new SslStream(stream)
            : new SslStream(stream, false, (_, certificate, chain, errors) => MatchesPin(certificate, errors, pin));
    }

    internal static bool MatchesPin(X509Certificate certificate, SslPolicyErrors errors, string pin)
    {
        // The pin replaces CA trust for this one LAN realm. The endpoint name/IP and validity still apply.
        if (certificate == null || (errors & ~SslPolicyErrors.RemoteCertificateChainErrors) != SslPolicyErrors.None)
            return false;
        using (var leaf = new X509Certificate2(certificate))
        using (SHA256 sha = SHA256.Create())
        {
            DateTime now = DateTime.UtcNow;
            if (now < leaf.NotBefore.ToUniversalTime() || now > leaf.NotAfter.ToUniversalTime()) return false;
            string actual = BitConverter.ToString(sha.ComputeHash(leaf.RawData)).Replace("-", string.Empty);
            return string.Equals(actual, pin, StringComparison.OrdinalIgnoreCase);
        }
    }
}
