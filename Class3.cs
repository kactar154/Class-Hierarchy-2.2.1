using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Class_Hierarchy
{
    internal class Mansion : House
    {
        public int sqaureFeet;
        public Mansion(string name, string location, int numberOfRooms,int squareFeet) : base(name, location, numberOfRooms)
        {
            this.sqaureFeet = squareFeet;
        }
    }
}





