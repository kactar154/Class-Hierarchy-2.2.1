using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_Hierarchy
{
    internal class House : Building
    {
        public int numberOfRooms;
        public House(string name, string location, int numberOfRooms) : base(name, location)
        {
            this.numberOfRooms = numberOfRooms;
        }
    }
}

