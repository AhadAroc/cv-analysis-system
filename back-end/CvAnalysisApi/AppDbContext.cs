using Microsoft.EntityFrameworkCore;
using CvAnalysisApi.Models;

namespace CvAnalysisApi;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<Candidate> Candidates { get; set; }
}