using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilmProj
{
    public class Film
    {
        public string Title {  get; set; }
        public int Year { get; set; }
        public List<string> Genre {  get; set; }
        public string Drector {  get; set; }
        public double Rating {  get; set; }
        public string Emoji {  get; set; }

        //makes ui a tad cleaner for better user experience
        public string GenreString => string.Join(", ", Genre);
    }
}
