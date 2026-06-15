using System.ComponentModel.DataAnnotations;

namespace FinanceApp.Models
{
    public class Expense // this expense class is in Model because it holds the users expense data
    {
        public int ID { get; set; } // defining a property for the expense class that can be set when an object is created
        [Required] // data annotation: making it so that the property 'Description' is required by the user... note we don't need this for Id since Id is created by default
        public string Description { get; set; } = null!; // Description must be nnon null when we're done with the constructor, but I just used null! (! is the null forgiving operator) to tell the compiler not to warn me about the null and that 'Description' will be assigned later.
        [Required] // making Amount required while also setting a minimum value allowed and displaying an error message when range is exceeded.
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be higher than 0.")]
        public double Amount { get; set; }
        [Required]
        public string Category { get; set; } = null!;
        public DateTime Date { get; set; } = DateTime.Now; // setting it to DateTime.Now tells the app to set the date of the expense to be the date at the time of creation
    }
}
