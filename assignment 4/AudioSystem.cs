using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_4
{
    internal class AudioSystem
    {
        private static AudioSystem _instance;

        private AudioSystem()
        {
        }
        
        public static AudioSystem GetInstance()
        {
            if (_instance == null)
            {
                _instance = new AudioSystem();
            }
            return _instance;
        }
    }
}
