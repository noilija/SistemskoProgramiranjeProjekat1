using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SysProj1
{
    // ovo je element koji se cuva u shmemRed (ConcurentQUeue)
    // cuvamo ga kako bismo pravom klijentu slali odgovor (zbog contexta)
    internal class ConcurentQueueElement
    {
        private string path;
        private HttpListenerContext context;

        public string Path { get => path; set => path = value; }
        public HttpListenerContext Context { get => context; set => context = value; }
    }
}
