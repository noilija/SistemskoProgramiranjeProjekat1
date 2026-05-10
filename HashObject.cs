using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysProj1
{

    // ovo je objekat koji se cuva u Dictionary
    internal class HashObject
    {

        private DateTime vreme;
        private string hashValue;

        public DateTime Vreme { get => vreme; set => vreme = value; }
        public string HashValue { get => hashValue; set => hashValue = value; }
    }
}
