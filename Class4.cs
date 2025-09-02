using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_Hierarchy
{
    internal class Apartment : House
    {
        public int sqaureFeet;
        public Apartment(string name, string location, int numberOfRooms, int squareFeet) : base(name, location, numberOfRooms)
        {
            this.sqaureFeet = squareFeet;
        }
    }
}

