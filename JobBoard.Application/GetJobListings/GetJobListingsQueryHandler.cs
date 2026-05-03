using JobBoard.Domain.JobListing;
using MediatR;

namespace JobBoard.Application.GetJobListings;

public class GetJobListingsQueryHandler : IRequestHandler<GetJobListingsQuery, List<JobListing>>
{
    private readonly IJobListingRepository _jobListingRepository;
    
    public GetJobListingsQueryHandler(IJobListingRepository jobListingRepository)
    {
        _jobListingRepository = jobListingRepository;
    }
    
    public Task<List<JobListing>> Handle(GetJobListingsQuery request, CancellationToken cancellationToken)
    {
        return _jobListingRepository.GetAllJobListings();
    }
}