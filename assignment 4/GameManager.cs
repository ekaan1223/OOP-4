using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_4
{
    internal class GameManager
    {
        public static int Score
        {
            get; private set;
        }

        public static void AddScore(int points)
        {
            Score += points;
        }
    }
}
