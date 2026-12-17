using System.ComponentModel.DataAnnotations;

namespace Balu_Tudor_Lab2.Models
{
    public class Authors
    {
        public int Id { get; set; }
        
        public string FirstName { get; set; }
    
        public string LastName { get; set; }
        [Display(Name = "Full Name")]
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }

        public ICollection<Book>? Books { get; set; }


    }
}
