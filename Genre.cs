using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6
{
    //- Base classdan miras alır
    //- Constructor: (name)
    //- Id avtomatik artsın(1-dən başlayaraq)

    internal class Genre : Base
    {
        private static int Idcounter = 1;
        public Genre(string name)
        {
            Id = Idcounter++;
            Name = name;
        }
    }
}
