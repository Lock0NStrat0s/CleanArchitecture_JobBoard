using JobBoard.Domain.JobListing;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Infrastructure.Repositories;

public class JobListingRepository : IJobListingRepository
{
    private readonly ApplicationDbContext _context;
    public JobListingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<JobListing>> GetAllJobListings()
    {
        return await _context.JobListings.ToListAsync();
    }

    public Task<JobListing> GetJobListingById(int id)
    {
        throw new NotImplementedException();
    }
}