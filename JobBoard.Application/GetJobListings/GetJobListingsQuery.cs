using JobBoard.Domain.JobListing;
using MediatR;

namespace JobBoard.Application.GetJobListings;

public record GetJobListingsQuery : IRequest<List<JobListing>>;