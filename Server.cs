using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

using System.Collections.Concurrent;
using System.IO;


    
namespace SysProj1
{
    internal static class Server
    {

        private static string folderPath= "D:\\Ilija\\Faks\\uni\\III_GOD\\VI\\SysProg\\proj\\SysProj1\\fajlovi\\";
        public static string FolderPath { get => folderPath; set => folderPath = value; }
        
        private readonly static object lockObj = new object();

        private static ConcurrentQueue<ConcurentQueueElement> shmemRed=new ConcurrentQueue<ConcurentQueueElement>();
        private static HashCache hesCache=new HashCache();


 


        public static async void  pokreniServer()
        {
            // kreiranje servera
            HttpListener server = new HttpListener();
            HashCache.startCashTimer();
            string url= "http://localhost:5050/";
            server.Prefixes.Add(url);
            
            try
            {
                // startovanje servera
                server.Start();
                Console.WriteLine($"--- Server uspesno pokrenut ---");
                Console.WriteLine($"Slusam na: {url}");
                Console.WriteLine("Any key + ENTER = Server.Stop...");

                // priprema niti i runnovanje servera na posebnu nit
                Thread serverThread = new Thread(() => serverRunning(server));
                serverThread.IsBackground = true;
                serverThread.Start();

                Console.ReadLine(); // da server ostane budan

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Greska: {ex.Message}");
            }
            finally
            {
                server.Stop();
            }
        }


        public static  void serverRunning(object? state)
        {
            if (state != null)
            {
                // kastovanje objekta
                HttpListener server = (HttpListener)state;

                //// kontrola radnika
                ///// radnik izvrsava hashOrCache 
                /// hash or cache je funkcija koja cita iz deljene memorije sledeci zahtev za obradu..
                /// ... proverava da li se podatak nalazi u Kesu ili treba da se hesira, i onda izvrsava hesiranje
                int brojRadnika = 3; 
                for (int i = 0; i < brojRadnika; i++)
                {
                    Thread consumer = new Thread(hashORcache);
                    consumer.IsBackground = true;
                    consumer.Name = $"Worker-{i}";
                    consumer.Start();
                }

                try
                {
                    while (server.IsListening)
                    {

                        // cekanje na zahtev 
                        HttpListenerContext context =  server.GetContext();

                        // Niti iz threadPool-a izdvajaju fajl iz URL-a preko funckije obradiRequest
                        ThreadPool.QueueUserWorkItem(_ =>
                                  obradiRequest(context)
                                   );
                    }
                }
                catch
                {
                    Console.WriteLine("Server je zaustavljen");
                }
            }
        }

        public static void hashORcache()
        {
            while (true)
            {

                ConcurentQueueElement sledeciZaObradu = null;


                // koristimo lock kako bismo obradjivali zahteve samo ukoliko ima necega u shmemRed
                // kada se nesto nadje unutar shmemReda onda se krece sa hesiranjem
                // shmemRed je deljena memorija unutar koje se stavljaju pristigli zahtevi
                lock (lockObj) // ulazimo u lock
                {
                    while (shmemRed.IsEmpty)
                    {
                        // Nit pusta lock i ceka Pulse. 
                        // kada dobije Pulse, ponovo uzima lock i nastavlja
                        Monitor.Wait(lockObj);
                    }
                    shmemRed.TryDequeue(out sledeciZaObradu);
                }
                // odavde se pusta lock 

                if (sledeciZaObradu != null)
                {
                    // ako posttoji sledeci path za obradu unutar kes memorije
                    HashObject obj = HashCache.ReadFromCache(sledeciZaObradu.Path);
                    if (obj != null)
                    {
                        // i salji ga browseru
                        sendToClient(obj.HashValue, sledeciZaObradu);
                    }
                    else // ako ne postoji onda ga hesuj i posalji
                    { 
                        hashAndSend(sledeciZaObradu);

                    }
                }
            }
        }


        public static void hashAndSend(ConcurentQueueElement sledeciZaObradu)
        {
            Hashing.hashujFajl(sledeciZaObradu.Path);
            HashObject obj = HashCache.ReadFromCache(sledeciZaObradu.Path);
            if (obj != null)
            {
                sendToClient(obj.HashValue, sledeciZaObradu);
            }
        }

        public static void obradiRequest(object? state)
        {
            // obradaRequesta podrazumeva izvlacenje iz URL-a fajl koji treba da se hesira 

            HttpListenerContext zahtev = (HttpListenerContext)state;

            // priprema path-a (iz zahtev se izvuce pristigli string)
            string filename = zahtev.Request.Url.AbsolutePath.Trim('/');
            string path1 = folderPath;
            string targetPath = path1 + filename;


            // dodavanje fajlPath-a u shmemRed i ispis u konzoli
            if (filename != string.Empty && filename != "favicon.ico")
            {
                ConcurentQueueElement tmp = new ConcurentQueueElement
                {
                    Context = zahtev,
                    Path = targetPath
                };

                lock (lockObj)
                {
                    shmemRed.Enqueue(tmp);

                    Console.WriteLine($"Dodato u deljeni red: {filename}");
                    // Budi nit koja spava u hashORcache
                    Monitor.Pulse(lockObj);
                }
            }

        }


        // ovo je samo slanje odgovora klijentu
       public static void sendToClient(string hes,ConcurentQueueElement el)
        {

            string imeFajla = Path.GetFileName(el.Path);

            byte[] buffer = System.Text.Encoding.UTF8.GetBytes($"Fajl: {imeFajla} Hes: {hes}");
            el.Context.Response.ContentLength64 = buffer.Length;
            el.Context.Response.OutputStream.Write(buffer, 0, buffer.Length);
            el.Context.Response.OutputStream.Close();
        }

    }
}
