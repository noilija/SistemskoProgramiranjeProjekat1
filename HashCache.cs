using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;


namespace SysProj1
{
    internal class HashCache
    {

        private static int timerDuration=25000; // default vrednost 1 min // u milisekundama
        private static int hashDuration = 60; // default vrenost u sekundama


        private static readonly ReaderWriterLockSlim cacheLock= new ReaderWriterLockSlim();
        // filepath/vreme+hash
        private static readonly Dictionary<string,HashObject> cache = new Dictionary<string,HashObject>();


        

        private static System.Timers.Timer cacheTimer;

        public static int TimerDuration { get => timerDuration; set => timerDuration = value; }
        public static int HashDuration { get => hashDuration; set => hashDuration = value; }

        public static void startCashTimer()
        {
            cacheTimer = new System.Timers.Timer(timerDuration);

            cacheTimer.Elapsed += cacheCleanup; 
            cacheTimer.AutoReset = true; 
            cacheTimer.Enabled = true;

        }


        public static void cacheCleanup(object source, System.Timers.ElapsedEventArgs e)
        {
            List<string> zaBrisanje = new List<string>();
            Console.WriteLine("------------- Tajmer je okinuo! ------------- \n");
            cacheLock.EnterReadLock();
            try
            {
                // prvo trazimo one koji su istekli
                foreach (var kvp in cache)
                {
                    if (DateTime.Now > kvp.Value.Vreme)
                    {
                        zaBrisanje.Add(kvp.Key);
                    }
                }
            }
            finally { cacheLock.ExitReadLock(); }

            //  drugo: brisemo ih
            if (zaBrisanje.Count > 0)
            {
                cacheLock.EnterWriteLock();
                try
                {
                    foreach (var kljuc in zaBrisanje)
                    {
                        cache.Remove(kljuc);
                    }
                }
                finally { cacheLock.ExitWriteLock(); }
            }


        }


        public static HashObject ReadFromCache(string key)
        {
            cacheLock.EnterReadLock();

            try
            {
                if(cache.TryGetValue(key, out HashObject result))
                {

                    string imeFajla = Path.GetFileName(key);
                    Console.WriteLine($"PROCITANO IZ CACHE-A ");
                    Console.WriteLine($"IME FAJLA: {imeFajla} \n HASH VALUE: {result.HashValue}");
                    Console.WriteLine("----------------\n");
                    //Console.WriteLine($"Procitani podatak iz cache-a: {result.HashValue}\n");
                    //result.Vreme = DateTime.Now.AddSeconds(HashDuration);
                    return result;
                }    
                else
                {
                    //throw new KeyNotFoundException($"Vrednost za fajl {key} nije pronadjena!");
                    Console.WriteLine($"Vrednost za fajl {key} nije pronadjena unutar CACHE-a!\n");
                    return null;
                }
            }
            catch (Exception e)
            {
                Console.Write(e.ToString());
                throw;
            }
            finally
            {
                cacheLock.ExitReadLock();
            }
        }

        // key je targetPath
        public static void WriteToCache(string key,string hashValue)
        {
            cacheLock.EnterWriteLock();
            try
            {
                HashObject tmp = new HashObject
                {

                    HashValue = hashValue,
                    Vreme = DateTime.Now.AddSeconds(hashDuration) // dodavanje vremena

                };
                cache[key] = tmp;


                string imeFajla = Path.GetFileName(key);
                Console.WriteLine($"UPIS U CACHE \n");
                Console.WriteLine($"IME FAJLA: {imeFajla} \n HASH VALUE: {cache[key].HashValue}");
                Console.WriteLine("----------------");
            }
            catch (Exception e)
            {
                Console.Write(e.ToString());
                throw;
            }
            finally
            {
                cacheLock.ExitWriteLock();
            }
        }


        public static void RemoveFromCache(string key)
        {
            cacheLock.EnterWriteLock();
            try
            {   
                //sta se desava ako ne postoji instanca sa datim kljucem?
                cache.Remove(key);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                throw;
            }
            finally
            {
                cacheLock.ExitWriteLock();
            }
        }
    }
}
