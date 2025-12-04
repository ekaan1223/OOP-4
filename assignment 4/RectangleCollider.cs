using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_4
{
    internal class RectangleCollider
    {
        public float Width
        {
            get; set;
        }
        public float Height
        {
            get; set;
        }
        public float Area()
        {
            return Width * Height;
        }
    }
}
