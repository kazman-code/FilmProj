using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilmProj
{
    public class HistoryData
        //json info needed for history
    {
        public string title { get; set; }
        public int year { get; set; }
        public string emoji { get; set; }
        public List<string> genre { get; set; }
        public DateTime viewedAt { get; set; }  
    }
}
