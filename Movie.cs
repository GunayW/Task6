using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Task6
{

    //- Base classdan miras alır
    //- Members:
    //- string Director → filmin rejissoru
    //- Genre Genre → filmin janrı
    //- int AgeLimit → filmin yaş məhdudiyyəti(13, 16, 18+)

    //- Constructor: (name, director, genre, ageLimit)
    //- Id avtomatik artsın(1-dən başlayaraq)


    internal class Movie : Base
    {
        private static int Idcounter = 1;
        private Genre? selectedGenre;

        public string Director { get; set; }
        public string Genre { get; set; }
        public int AgeLimit { get; set; }
        public Movie(string name, int id, string director, string genre, int agelimit)
        {
            Id = Idcounter++;
            Director = director;
            Genre = genre;
            AgeLimit = agelimit;
        }

        public Movie(string? name, string? director, Genre? selectedGenre, int ageLimit)
        {
            Name = name;
            Director = director;
            this.selectedGenre = selectedGenre;
            AgeLimit = ageLimit;
        }
    }
}
