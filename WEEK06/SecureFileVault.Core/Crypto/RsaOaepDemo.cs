using System.Security.Cryptography;
using System.Text;

namespace SecureFileVault.Core.Crypto;

// Task 6.13 - asymmetric crypto, concept-level only (the project does not
// use RSA).
//
// Which key does what:
//   - ENCRYPT with the recipient's PUBLIC key; only their PRIVATE key decrypts.
//   - SIGN with your PRIVATE key; anyone verifies with your PUBLIC key.
//
// Size limit: RSA encrypts ONE block no bigger than the modulus minus the
// padding overhead. For 2048-bit RSA with OAEP-SHA256 that's
// 256 - 2*32 - 2 = 190 bytes. RSA cannot do bulk data, and it's ~1000x
// slower than AES.
//
// Hybrid RSA+AES (what TLS does, conceptually): generate a random AES key,
// encrypt the bulk data with AES, and use RSA (or, in modern TLS, ECDHE key
// agreement authenticated by an RSA/ECDSA signature) only to move or agree
// that small symmetric key. You get the key distribution of public-key
// crypto and the speed of AES.
public sealed class RsaOaepDemo : IDisposable
{
    private readonly RSA _rsa = RSA.Create(2048);

    public int KeySizeBits => _rsa.KeySize;

    // 2048/8 - 2*hashLen(32) - 2
    public int MaxPlaintextBytes => _rsa.KeySize / 8 - 2 * 32 - 2;

    public byte[] PublicKey => _rsa.ExportSubjectPublicKeyInfo();

    // Encrypts with ONLY the public key, as a sender who has nothing else would.
    public byte[] EncryptWithPublicKey(string message)
    {
        using var publicOnly = RSA.Create();
        publicOnly.ImportSubjectPublicKeyInfo(PublicKey, out _);
        return publicOnly.Encrypt(Encoding.UTF8.GetBytes(message), RSAEncryptionPadding.OaepSHA256);
    }

    public string DecryptWithPrivateKey(byte[] ciphertext) =>
        Encoding.UTF8.GetString(_rsa.Decrypt(ciphertext, RSAEncryptionPadding.OaepSHA256));

    public void Dispose() => _rsa.Dispose();
}
