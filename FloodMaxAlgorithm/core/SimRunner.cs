using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FloodMaxAlgorithm.core
{
    public class SimRunner
    {
        private SimManager _simManager;
        private int _tickInterval;
        private double _timeAccumulator = 0.0;

        private TimeSpan _lastTickTime;
        private double _deltaTime;

        public int TickInterval
        {
            get => _tickInterval;
            set
            {
                _tickInterval = value;
            }
        }

        public SimManager SimManager { get => _simManager; private set => _simManager = value; }

        public SimRunner(int minUID, int maxUID, int networkDiameter, bool assignRandomTasks, params List<Node> nodes)
        {
            SimManager = new SimManager(networkDiameter, nodes);
            SimManager.InitialiseNodes(assignRandomTasks, minUID, maxUID);
        }
        public void StartSimulation(bool produceStatistics = true, bool verboseStatistics = false)
        {
            for (int round = 0; round <= _simManager.NetworkDiameter; round++)
            {
                SimManager.Update(round);
            }
            if (produceStatistics) SimManager.ProduceStatistics(verboseStatistics);
        }
    }
}