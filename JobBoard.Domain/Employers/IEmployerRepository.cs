namespace JobBoard.Domain.Employers;

public interface IEmployerRepository
{
    Task<List<Employer>> GetAllEmployers();
}