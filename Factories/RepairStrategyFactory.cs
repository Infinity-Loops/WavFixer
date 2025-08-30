using System.Collections.Generic;
using System.Linq;
using WavFixer.Interfaces;
using WavFixer.Strategies;

namespace WavFixer.Factories
{
    public class RepairStrategyFactory
    {
        private readonly List<IWavRepairStrategy> _strategies;

        public RepairStrategyFactory()
        {
            _strategies = new List<IWavRepairStrategy>
            {
                new RawDataRepairStrategy(),
                new NAudioRepairStrategy()
            };
        }

        public IEnumerable<IWavRepairStrategy> GetStrategies()
        {
            return _strategies.OrderBy(s => s.Priority);
        }

        public void RegisterStrategy(IWavRepairStrategy strategy)
        {
            _strategies.Add(strategy);
        }
    }
}