namespace CricketSim.Simulation
{
    public class SimulationRunner
    {
        private readonly ISeasonSimulator _seasonSimulator;

        public SimulationRunner(ISeasonSimulator seasonSimulator)
        {
            _seasonSimulator = seasonSimulator;
        }

        public void Run(int startYear, int endYear)
        {
            _seasonSimulator.SimulateYears(startYear, endYear);
        }

        public void RunDefault()
        {
            Run(2010, 2015);
        }
    }
}
