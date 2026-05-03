using JobBoard.Domain.Abstractions;

namespace JobBoard.Domain.JobListing;

public class JobListing : Entity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Location { get; set; }
    public decimal Salary { get; set; }
    public bool IsActive { get; set; } = true;
}