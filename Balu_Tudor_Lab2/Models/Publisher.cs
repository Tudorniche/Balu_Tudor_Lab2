using System.ComponentModel.DataAnnotations;

namespace Balu_Tudor_Lab2.Models
{
    public class Publisher
    {
        public int ID { get; set; }
        public string PublisherName { get; set; }

        [ScaffoldColumn(false)]

        public ICollection<Book>? Books { get; set; }
        public string LastName { get; internal set; }
        public string FirstName { get; internal set; }
    }
}
