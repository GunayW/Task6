namespace Task6
{
    class Program
    {
        static Genre[] genres = new Genre[0];
        static Movie[] movies = new Movie[0];
        static Theater[] theaters = new Theater[0];

        static void Main()
        {
        startt:
            Console.WriteLine("M");
                Console.WriteLine("1. Yeni teatr yarat");
                Console.WriteLine("2. Yeni janr yarat");
                Console.WriteLine("3. Yeni film yarat");
                Console.WriteLine("4. Teatra daxil ol");
                Console.WriteLine("5. Proqramdan çıx");
                Console.Write("Seçiminiz: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": CreateTheater(); goto startt;
                    case "2": CreateGenre(); goto startt;
                    case "3": CreateMovie(); goto startt;
                    case "4": EnterTheater(); goto startt;
                    case "5": return;
                    default: Console.WriteLine("Yanlış seçim");goto startt;
                }
            
        }
        //gpt  ile yazmisam bu
        //hisseni muellim
        //vicdan ezabiiii :((
        static void CreateTheater()
        {
            Console.Write("Teatrın adını daxil edin: ");
            string name = Console.ReadLine();
            Theater t = new Theater(name);

            Array.Resize(ref theaters, theaters.Length + 1);
            theaters[theaters.Length - 1] = t;

            Console.WriteLine($"✅ Teatr yaradıldı: {t.Name}");
        }
        static void CreateGenre()
        {
            Console.Write("Janrın adını daxil edin: ");
            string name = Console.ReadLine();
            Genre g = new Genre(name);

            Array.Resize(ref genres, genres.Length + 1);
            genres[genres.Length - 1] = g;

            Console.WriteLine($"Janr yaradıldı: {g.Name}");
        }
        static void CreateMovie()
        {
            if (genres.Length == 0)
            {
                Console.WriteLine("Əvvəlcə janr yaradın!");
                return;
            }

            Console.Write("Filmin adını daxil edin: ");
            string name = Console.ReadLine();

            Console.Write("Rejissorun adını daxil edin: ");
            string director = Console.ReadLine();

            Console.WriteLine("Mövcud janrlar:");
            foreach (var g in genres)
                Console.WriteLine(g);

            Console.Write("Janr ID seçin: ");
            int genreId = int.Parse(Console.ReadLine());
            Genre selectedGenre = null;
            foreach (var g in genres)
            {
                if (g.Id == genreId)
                {
                    selectedGenre = g;
                    break;
                }
            }

            Console.Write("Filmin yaş məhdudiyyətini daxil edin (13,16,18): ");
            int ageLimit = int.Parse(Console.ReadLine());

            Movie m = new Movie(name, director, selectedGenre, ageLimit);
            Array.Resize(ref movies, movies.Length + 1);
            movies[movies.Length - 1] = m;

            Console.WriteLine($"Film yaradıldı: {m.Name}");
        }
        static void EnterTheater()
        {
            if (theaters.Length == 0)
            {
                Console.WriteLine("Heç bir teatr yaradılmayıb!");
                return;
            }

            Console.WriteLine("Mövcud teatrlar:");
            foreach (var t in theaters)
                Console.WriteLine($"{t.Id}. {t.Name}");

            Console.Write("Teatr ID seçin: ");
            int theaterId = int.Parse(Console.ReadLine());

            Theater selected = null;
            foreach (var t in theaters)
            {
                if (t.Id == theaterId)
                {
                    selected = t;
                    break;
                }
            }

            if (selected == null)
            {
                Console.WriteLine("Teatr tapılmadı!");
                return;
            }

            while (true)
            {
                Console.WriteLine($"{selected.Name} Teatr Menyusu:");
                Console.WriteLine("1. Film elave et");
                Console.WriteLine("2. Filmleri goster");
                Console.WriteLine("3. Teatrdan çıx");
                Console.Write("Seçiminiz: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    if (movies.Length == 0)
                    {
                        Console.WriteLine("Once film yaradın!");
                        continue;
                    }

                    Console.WriteLine(" filmlər:");
                    foreach (var m in movies)
                        Console.WriteLine(m);

                    Console.Write("elave etmek istediyiniz filmin ID daxil edin: ");
                    int movieId = int.Parse(Console.ReadLine());
                    Movie selectedMovie = null;

                    foreach (var m in movies)
                        if (m.Id == movieId)
                            selectedMovie = m;

                    if (selectedMovie != null)
                        selected.AddMovie(selectedMovie);
                    else
                        Console.WriteLine("film tapilmdi");
                }
                else if (choice == "2")
                {
                    selected.ListAllMovies();
                }
                else if (choice == "3")
                {
                    Console.WriteLine(" menyuya qayıdılır");
                    break;
                }
                else
                {
                    Console.WriteLine("Yanlış seçim");
                }
            }
        }
    }
}

