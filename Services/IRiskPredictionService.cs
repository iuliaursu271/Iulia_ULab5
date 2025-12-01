using System.Threading.Tasks;
using Iulia_ULab5.Models;

namespace Iulia_ULab5.Services
{
    public interface IRiskPredictionService
    {
        Task<string> PredictRiskAsync(RiskInput input);
    }
}
