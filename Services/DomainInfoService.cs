namespace QSSAFApp.Services;
// Dummy implementation for later replacement with a real WHOIS/API query in furture updates.
public interface IDomainInfoService
{
    Task<int?> GetDomainAgeDaysAsync(string host);
}

public class StubDomainInfoService : IDomainInfoService
{
    public Task<int?> GetDomainAgeDaysAsync(string host)
    {
        
        return Task.FromResult<int?>(null);
    }
}
