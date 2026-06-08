using System.Security.Cryptography;
using System.Text;

namespace TaxisSMG.Datos
{
    public static class Encriptador
    {
        /// <summary>
        /// Calcula el hash SHA-256 de una cadena de texto.
        /// </summary>
        /// <param name="texto">Texto a encriptar.</param>
        /// <returns>Cadena hexadecimal del hash.</returns>
        public static string CalcularSHA256(string texto)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto));
                var sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}
