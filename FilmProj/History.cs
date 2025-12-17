using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilmProj
{
    public class History
    {

        //keeps track of when something is selected
        public string title {  get; set; }
        public string emoji { get; set; }
        public List<string> Genre { get; set; }
        public int year { get; set; }
        public DateTime Timestamp {  get; set;   }
    }
}
