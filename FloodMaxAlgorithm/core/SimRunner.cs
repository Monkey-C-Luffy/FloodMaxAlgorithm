using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FloodMaxAlgorithm.core
{
    public class SimRunner
    {
        private SimManager _simManager;

        public SimManager SimManager { get => _simManager; private set => _simManager = value; }

        public SimRunner(int networkDiameter, params List<Node> nodes)
        {
            SimManager = new SimManager(networkDiameter, nodes);
        }
        public void StartSimulation(bool produceStatistics = true, bool verboseStatistics = false)
        {
            _simManager.isRunning = true;
            //While the sim manager is running, we loop
            while (_simManager.isRunning)
            {
                //Call update of sim manager
                SimManager.Update();
            }
            if (produceStatistics) SimManager.ProduceStatistics(verboseStatistics);
        }
    }
}