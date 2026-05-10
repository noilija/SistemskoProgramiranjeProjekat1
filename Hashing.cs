using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace SysProj1
{
    static class Hashing
    {

        public static void hashujFajl(string path)
        {
            
            try
            {

                using (SHA256 sha256 = SHA256.Create())
                {
                    using (FileStream stream = File.OpenRead(path))
                    {
                        // hesiranje 
                        byte[] hashBytes = sha256.ComputeHash(stream);
                        string hashString = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();

                        // prikaz u konzoli
                        Console.WriteLine("\n--------HASHOVANJE");
                        string imeFajla=Path.GetFileName(path);
                        Console.WriteLine($"Fajl: {imeFajla}");
                        Console.WriteLine($"SHA256 Heš: {hashString}");
                        Console.WriteLine("----------------\n");
                        // ubacivanje u hes memoriju
                        HashCache.WriteToCache(path, hashString);
                        
                    }
                }
            }
            catch (FileNotFoundException)
            {
                // ako nema fajla
                Console.WriteLine($"HESOVANJE\n Greška: Fajl na putanji '{path}' nije pronadjen.");
               
            }
        }


    }

}
