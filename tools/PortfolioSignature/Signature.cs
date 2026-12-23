using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text.Json;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.Security;

internal sealed record Proof(string PublicKey, string Signature)
{
    internal static readonly MLDsaParameters Algorithm = MLDsaParameters.ml_dsa_87;

    internal static MLDsaPrivateKeyParameters Generate()
    {
        var generator = new MLDsaKeyPairGenerator();
        generator.Init(new MLDsaKeyGenerationParameters(new SecureRandom(), Algorithm));
        return (MLDsaPrivateKeyParameters)generator.GenerateKeyPair().Private;
    }

    internal static string Fingerprint(byte[] publicKey) =>
        Convert.ToHexString(SHA384.HashData(publicKey));

    internal static Proof Sign(byte[] document, MLDsaPrivateKeyParameters key)
    {
        var signer = new MLDsaSigner(Algorithm, false);
        signer.Init(true, key);
        signer.BlockUpdate(document);
        var proof = new Proof(Convert.ToBase64String(key.GetPublicKeyEncoded()),
                              Convert.ToBase64String(signer.GenerateSignature()));
        proof.Verify(document, Fingerprint(key.GetPublicKeyEncoded()));
        return proof;
    }

    internal void Verify(byte[] document, string? trustedPin)
    {
        if (string.IsNullOrWhiteSpace(trustedPin))
            throw new InvalidDataException("Empreinte de confiance PORTFOLIO_MLDSA_SHA384 absente.");
        var pub = Convert.FromBase64String(PublicKey);
        if (!string.Equals(Fingerprint(pub), trustedPin.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("La clé publique ne correspond pas à l’empreinte de confiance.");
        var verifier = new MLDsaSigner(Algorithm, false);
        verifier.Init(false, MLDsaPublicKeyParameters.FromEncoding(Algorithm, pub));
        var sig = Convert.FromBase64String(Signature);
        verifier.BlockUpdate(document);
        if (sig.Length != verifier.GetMaxSignatureSize() || !verifier.VerifySignature(sig))
            throw new InvalidDataException("Signature ML-DSA-87 invalide. Vérifier les fichiers et leur provenance.");
    }

    internal void Save(string file)
    {
        var full = Path.GetFullPath(file);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        string temporary = full + "." + Guid.NewGuid().ToString("N");
        try
        {
            File.WriteAllBytes(temporary, JsonSerializer.SerializeToUtf8Bytes(this));
            File.Move(temporary, full, overwrite: true);
        }
        finally { File.Delete(temporary); }
    }

    internal static Proof Read(string path) =>
        JsonSerializer.Deserialize<Proof>(File.ReadAllBytes(path)) ?? throw new InvalidDataException("Preuve absente.");
}

[SupportedOSPlatform("windows")]
internal static class WindowsKey
{
    private static string KeyFile
    {
        get
        {
            string root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (!Path.IsPathFullyQualified(root)) throw new IOException("Profil local Windows introuvable.");
            return Path.Combine(root, "PolLessire", "Portfolio", "mldsa87-v1.dpapi");
        }
    }

    internal static MLDsaPrivateKeyParameters Load(bool create = false)
    {
        string file = KeyFile;
        if (create && !File.Exists(file))
        {
            var key = Proof.Generate();
            var secret = key.GetEncoded();
            try
            {
                var encrypted = ProtectedData.Protect(secret, null, DataProtectionScope.CurrentUser);
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                using var output = new FileStream(file, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                output.Write(encrypted);
                output.Flush(true);
            }
            finally { CryptographicOperations.ZeroMemory(secret); }
        }
        var clear = ProtectedData.Unprotect(File.ReadAllBytes(file), null, DataProtectionScope.CurrentUser);
        try { return MLDsaPrivateKeyParameters.FromEncoding(Proof.Algorithm, clear); }
        finally { CryptographicOperations.ZeroMemory(clear); }
    }
}
