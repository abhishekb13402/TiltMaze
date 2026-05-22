using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiltMaze.Models
{
    public class Player
    {
        public double X { get; set; }

        public double Y { get; set; }

        public double Speed { get; set; } = 10;

        public double Size { get; set; } = 40;
    }
}
