using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.Dto
{
    public class MovieDto
    {
        public int Id { get; set; }
        public string Xml { get; set; }
    }
    public class movies
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public string Year { get; set; }
    }
}
