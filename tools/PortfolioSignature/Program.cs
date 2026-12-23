using System.Security.Cryptography;
using Org.BouncyCastle.Crypto.Parameters;

const string pinName = "PORTFOLIO_MLDSA_SHA384";
string? pin = Environment.GetEnvironmentVariable(pinName);
try
{
    switch (args)
    {
        case ["test"]:
            SelfTest();
            break;
        case ["sign", var data, var output]:
        {
            var files = PublicData.Project(data);
            var key = LocalKey();
            string fingerprint = Proof.Fingerprint(key.GetPublicKeyEncoded());
            if (File.Exists(output) && Proof.Read(output).PublicKey != Convert.ToBase64String(key.GetPublicKeyEncoded()))
                throw new InvalidDataException("La preuve existante utilise une autre clé. Contrôler la rotation manuellement.");
            var document = PublicData.Manifest(files);
            Proof.Sign(document, key).Save(output);
            Proof.Read(output).Verify(document, fingerprint);
            Console.WriteLine("Huit fichiers publics signés et vérifiés. Empreinte de la clé publique uniquement");
            Console.WriteLine($"{pinName}={fingerprint}");
            break;
        }
        case ["check", var source, var attestation]:
            Proof.Read(attestation).Verify(PublicData.Manifest(PublicData.Project(source)), pin);
            Console.WriteLine("Les huit fichiers destinés à Pages sont authentifiés.");
            break;
        case ["prepare", var source, var attestation, var temp]:
        {
            var files = PublicData.Project(source);
            Proof.Read(attestation).Verify(PublicData.Manifest(files), pin);
            PublicData.Prepare(files, temp);
            Console.WriteLine("Données publiques vérifiées puis préparées.");
            break;
        }
        case ["published", var path, var attestation]:
            Proof.Read(attestation).Verify(PublicData.Manifest(PublicData.Published(path)), pin);
            Console.WriteLine("Les huit fichiers publiés correspondent à la signature. Copies compressées contrôlées.");
            break;
        case ["sign-file", var file]:
        {
            var key = LocalKey();
            var output = file+".mldsa.json";
            if (File.Exists(output)) throw new IOException("Une signature existe déjà pour ce fichier.");
            Proof.Sign(PublicData.BinaryManifest(file), key).Save(output);
            Console.WriteLine($"{pinName}={Proof.Fingerprint(key.GetPublicKeyEncoded())}");
            break;
        }
        case ["verify-file", var file]:
            Proof.Read(file+".mldsa.json").Verify(PublicData.BinaryManifest(file), pin);
            Console.WriteLine("Signature du contenu binaire valide.");
            break;
        default:
            throw new ArgumentException("Commandes disponibles — test, sign, check, prepare, published, sign-file, verify-file.");
    }
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine("ARRÊT — " + error.Message);
    return 1;
}

static MLDsaPrivateKeyParameters LocalKey()
{
    if (!OperatingSystem.IsWindows() || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CI")))
        throw new PlatformNotSupportedException("La signature persistante exige une session Windows locale hors CI.");
    return WindowsKey.Load(create:true);
}

static void SelfTest()
{
    var generated = Proof.Generate();
    var encoded = generated.GetEncoded();
    MLDsaPrivateKeyParameters key;
    try { key = MLDsaPrivateKeyParameters.FromEncoding(Proof.Algorithm, encoded); }
    finally { CryptographicOperations.ZeroMemory(encoded); }
    byte[] bytes = [0,97,115,109,1,0,0,0]; // Module WebAssembly vide
    var signature = Proof.Sign(bytes,key);
    string pin = Proof.Fingerprint(generated.GetPublicKeyEncoded());
    signature.Verify(bytes,pin);
    MustReject(() => signature.Verify(bytes,null));
    MustReject(() => signature.Verify(bytes,Proof.Fingerprint(Proof.Generate().GetPublicKeyEncoded())));
    bytes[7] ^= 1;
    MustReject(() => signature.Verify(bytes,pin));
    Console.WriteLine("ML-DSA-87 OK. Binaire vérifié. Modification d’un bit, clé différente et empreinte absente refusées.");

    static void MustReject(Action verify)
    {
        try { verify(); }
        catch (InvalidDataException) { return; }
        throw new Exception("Le contrôle aurait dû échouer.");
    }
}
