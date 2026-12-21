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
            SimManager.isRunning = true;
            //Be sure to set the _lastTickTime to be now
            _lastTickTime = DateTime.Now.TimeOfDay;
            while (SimManager.isRunning)
            {
                _deltaTime = (DateTime.Now.TimeOfDay - _lastTickTime).TotalMilliseconds;
                //If we have reached equal or more time as _tickInterval we must update.
                //We need to convert our _tickInterval of ms, to a seconds value
                if (_deltaTime >= _tickInterval)
                {
                    //_deltaTime should be the time between each update
                    Update(_deltaTime);
                    _lastTickTime = DateTime.Now.TimeOfDay;
                }
            }
            if (produceStatistics) SimManager.ProduceStatistics(verboseStatistics);
        }
        public void Update(double deltaTime)
        {
            SimManager.Update(deltaTime);
        }
    }
}