using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task6
{
    //Movie Theaters Task
    //Base class

    //- Abstract, obyekt yaradıla bilməz

    //- Members:
    //- int Id → yalnız özündən və miras verdiyi classlardan set edilə bilər
    //- string Name → yalnız özündən və miras verdiyi classlardan set edilə bilər
    public abstract class Base
    {
        public int Id { get; protected set; }
        public string Name { get; protected set; }
    }
}
