namespace backend_rozetka.Models;

public sealed class Review
{
    public int Id { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
}
