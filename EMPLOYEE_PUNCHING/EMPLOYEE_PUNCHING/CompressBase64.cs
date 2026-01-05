using Pipelines.Sockets.Unofficial.Arenas;
using System.IO.Compression;

namespace EMPLOYEE_PUNCHING
{
    public class CompressBase64
    {
        public static string CompressImage(string base64String , string mimeType)
        {
            byte[] bytes = Convert.FromBase64String(base64String);

            using (MemoryStream ms = new MemoryStream())
            {
                using (BrotliStream brotli = new BrotliStream(ms, CompressionMode.Compress))
                {
                    brotli.Write(bytes, 0, bytes.Length);
                }
                // string base64 = Convert.ToBase64String(ms.ToArray());
              
                byte[] compressedData = ms.ToArray();
                string base64 = Convert.ToBase64String(compressedData);
                string result= $"data:{mimeType};base64,{base64}";

                return result;
                // return Convert.ToBase64String(ms.ToArray());
            }


        }
    }
}
