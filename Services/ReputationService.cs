using QSSAFApp.Services.Models;
namespace QSSAFApp.Services
{
    public class ReputationService
    {
        public async Task<(double Score, ControlFinding Finding)> CheckAsync(Uri uri){
            await Task.CompletedTask; //
            return (0.8, new ControlFinding("Reputation check","No known threats (offline stub)","QSSAF-REP-01"));
        }
    }
}
