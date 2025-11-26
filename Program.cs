using System.Reflection;

namespace gyak
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Movies> novielist = new List<Movies>();
            novielist.Add(new Movies("anyad", 120, 2000, 8));
            novielist.Add(new Movies("sixseven", 90, 1990, 4));
            novielist.Add(new Movies("nem", 170, 2000, 6));

            novielist[1].NewRating(10);

            for (int i = 0; i < novielist.Count; i++)
            {
                Movies movie = novielist[i];
                Console.WriteLine(movie.ToString());
               

            }
            Console.WriteLine("---------------------------");
            foreach (Movies movie in novielist)
            {
                if (movie.SixSeven())
                {

                    Console.WriteLine(movie);
                }
            }

        }

            
           
            
            
            
        

        public class Movies
        {

            public string title { get; set; }
            public int lenght { get; set; }
            public int year { get; set; }
            public double rating { get; set; }


            public Movies(string title, int lenght, int year, double rating)
            {
                this.title = title;
                this.lenght = lenght;
                this.year = year;
                this.rating = rating;
            }

            public  override string ToString()
            {
                return $"{title},{rating},{lenght},{year}";
            }

            public void NewRating(int newRating)
            {
                rating = newRating;
            }

            public bool SixSeven()
            {
                return lenght >= 120;
               
            }
        }
    }
}
