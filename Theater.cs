using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6 { 

//- Base classdan miras alır
//- Members:
//- Movie[] _movies → teatr repertuarındakı filmlər

//- Constructor: (name)
//- Id avtomatik artsın(1-dən başlayaraq)
//- AddMovie(Movie movie) → repertuara film əlavə etmək(əgər film artıq varsa əlavə olunmasın, xəbərdarlıq verilsin)
//- ListAllMovies() → teatr repertuarındakı filmləri göstərmək
//- RemoveMovie(Movie movie) → teatr repertuarından film silmək, ekrana məlumat çıxır
internal class Theater : Base
{
    private static int Idcounter=1;
        private Movie[] _movies = new Movie[100];
    private int Moviecounter = 0;
    public Theater(string name)
    {
        Id = Idcounter++;
        Name = name;
    }
    public void AddMovie(Movie movie)
    {
        for (int i = 0; i < _movies.Length; i++)
        {
            if (_movies[i]==movie)
            {
                Console.WriteLine($"Movie already exist");
                return;
            }
            else
            {
                _movies[Moviecounter++] = movie;
            }
        }
    }
    public void ListAllMovies()
    {
        foreach (var movie in _movies)
        {
            Console.WriteLine($"{movie.Name}");
        }
    }



}
}