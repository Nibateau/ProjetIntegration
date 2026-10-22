using System;
namespace ProjetIntegration.Services;

public class LogService
{
    private readonly AppDbContext _dbContext;

    public LogService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Log log)
    {
        _dbContext.Logs.Add(log);
        await _dbContext.SaveChangesAsync();
    }
}
