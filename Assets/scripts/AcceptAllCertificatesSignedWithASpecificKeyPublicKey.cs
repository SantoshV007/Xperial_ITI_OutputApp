using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.Networking;
using System.Security.Cryptography.X509Certificates;

// Based on https://www.owasp.org/index.php/Certificate_and_Public_Key_Pinning#.Net
// Class to handle certificate validation for public key pinning.
class AcceptAllCertificatesSignedWithASpecificKeyPublicKey : CertificateHandler
{
    // Encoded RSAPublicKey
    // Public key in string format (commented out).
    //public string PUB_KEY = "MIIESzCCAzOgAwIBAgIJAOOzQIgPRccRMA0GCSqGSIb3DQEBCwUAMIG7MQswCQYDVQQGEwItLTESMBAGA1UECAwJU29tZVN0YXRlMREwDwYDVQQHDAhTb21lQ2l0eTEZMBcGA1UECgwQU29tZU9yZ2FuaXphdGlvbjEfMB0GA1UECwwWU29tZU9yZ2FuaXphdGlvbmFsVW5pdDEeMBwGA1UEAwwVbG9jYWxob3N0LmxvY2FsZG9tYWluMSkwJwYJKoZIhvcNAQkBFhpyb290QGxvY2FsaG9zdC5sb2NhbGRvbWFpbjAeFw0yMzExMDYwODMzMTZaFw0yNDExMDUwODMzMTZaMIG7MQswCQYDVQQGEwItLTESMBAGA1UECAwJU29tZVN0YXRlMREwDwYDVQQHDAhTb21lQ2l0eTEZMBcGA1UECgwQU29tZU9yZ2FuaXphdGlvbjEfMB0GA1UECwwWU29tZU9yZ2FuaXphdGlvbmFsVW5pdDEeMBwGA1UEAwwVbG9jYWxob3N0LmxvY2FsZG9tYWluMSkwJwYJKoZIhvcNAQkBFhpyb290QGxvY2FsaG9zdC5sb2NhbGRvbWFpbjCCASIwDQYJKoZIhvcNAQEBBQADggEPADCCAQoCggEBAOlEPlV1XHwZmdeeSYvQ4hDo3+qk5Z/4iuPUNvYOU52fGJ/47toUHhW4w+TZFXAwn6vGM0/1GGFK+mK+5/gKPyM9p6ZUNTP+IrjXsuGAyxLg8y6sytwVPfDnl9YVH1RYpCxkol86WXfAmLfWpqT7xEohZC3lAFKfzHZMxH0HHT5bvonTqxtewIKAuSsT6o0cKNwFPinpq/rJTWe1sHro0+EsJia+bUuDj4W1cRvGupe4TBvRjVkr4iZAjPOkK7fhPoDPZjL9j6xuO7YWKZFBu2abz2hakBL2ofwYBYOe8+3+WkXO5WRtVmjcx92k+kkZ00MtcuNFLTLpW7tIPELXPoECAwEAAaNQME4wHQYDVR0OBBYEFGdfsK9PVOG9fA3WfznWDdIFhzMbMB8GA1UdIwQYMBaAFGdfsK9PVOG9fA3WfznWDdIFhzMbMAwGA1UdEwQFMAMBAf8wDQYJKoZIhvcNAQELBQADggEBAJdu2bldPrOPs187WU6EGWqdU3e+2qMyHjdT9VtGJcoEV9N1AkPyvwPQoQw3XEMQBWY4FhtwAj3Lik5WRwRfnBuHVEZ7TxdJRIhvlc13s0uQxeFlMVr2KvsbekmdIO/kQEWjzlZm0onwEm9kTpASFoeNW27YV29qb2uQAJxILQOTSldXMK+grEATG82ABmTCfresWfkkSyZnwypt1kB0fHa5+6HblB2cSkR00Lt286pdjoAAbp9UgHg4n+n16eu5UkRXXWCDJfejvKLrJMIfu6lVGrLq/Jedx4aNccrLa+8NDC9xEEIG3UV57bUWoru4dF42CyDGTLRP5x2y6X0LSZI=";

    // Public key in string format.
    public string PUB_KEY = "3082010A0282010100E9443E55755C7C1999D79E498BD0E210E8DFEAA4E59FF88AE3D436F60E539D9F189FF8EEDA141E15B8C3E4D91570309FABC6334FF518614AFA62BEE7F80A3F233DA7A6543533FE22B8D7B2E180CB12E0F32EACCADC153DF0E797D6151F5458A42C64A25F3A5977C098B7D6A6A4FBC44A21642DE500529FCC764CC47D071D3E5BBE89D3AB1B5EC08280B92B13EA8D1C28DC053E29E9ABFAC94D67B5B07AE8D3E12C2626BE6D4B838F85B5711BC6BA97B84C1BD18D592BE226408CF3A42BB7E13E80CF6632FD8FAC6E3BB616299141BB669BCF685A9012F6A1FC1805839EF3EDFE5A45CEE5646D5668DCC7DDA4FA4919D3432D72E3452D32E95BBB483C42D73E810203010001";

    // Overrides the base ValidateCertificate method.
    protected override bool ValidateCertificate(byte[] certificateData)
    {
        // Creates an X509Certificate2 object from the certificate data.
        X509Certificate2 certificate = new X509Certificate2(certificateData);
        // Retrieves the public key string from the certificate.
        string pk = certificate.GetPublicKeyString();
        // This check is commented out, meaning it will always return true.
        //if (pk.Equals(PUB_KEY))
            // Returns true, allowing all certificates.
            return true;

        // Bad dog
        // This line is unreachable due to the previous return.
        return false;
    }
}