using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operators
{
    internal class BoxCollection
    {
        private Box[] boxes;

        public BoxCollection(int size)
        {
            boxes = new Box[size];
        }

        public Box this[int index]
        {
            get { 
                return boxes[index]; 
            }
            set { 
                boxes[index] = value;
            }
        }
    }
}
