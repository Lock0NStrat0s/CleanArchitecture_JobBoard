namespace JobBoard.Domain.JobListing;

public interface IJobListingRepository
{
    Task<List<JobListing>> GetAllJobListings();
    Task<JobListing> GetJobListingById(int id);
}