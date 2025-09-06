using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operators
{
    internal class Box
    {
        public double Value { get; set; }
        public Box(double value) { 
        this.Value = value;
        }

        //operators
    public static Box operator +(Box a,Box b)
        {
            return new Box(a.Value + b.Value);
        }
    
        public static Box operator -(Box a, Box b)
        {
            return new Box(a.Value + b.Value);
        }
    
    public static Box operator *(Box a, Box b)
        {
            return new Box(a.Value + b.Value);
        }
        public static Box operator /(Box a, Box b)
        {
            return new Box(a.Value + b.Value);
        }
        public static Box operator %(Box a, Box b)
        {
            return new Box(a.Value + b.Value);
        }
        public static bool operator ==(Box a, Box b)
        {
            if (ReferenceEquals(a, b)) return true;     
            if (a is null || b is null) return false;    
            return a.Value == b.Value;                
        }

        public static bool operator !=(Box a, Box b)
        {
            return a != b;
        }


    }
}
