namespace HomeWork5_Library.Models;

public partial class Author
{
    
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public int IdBook { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}