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
        public bool isRunning = false;

        public int TickInterval
        {
            get => _tickInterval;
            set
            {
                _tickInterval = value;
            }
        }
        public SimRunner(int minUID, int maxUID, int networkDiameter, params List<Node> nodes)
        {
            _simManager = new SimManager(minUID, maxUID, networkDiameter, nodes);
            _simManager.InitialiseNodes();
        }
        public void StartSimulation()
        {
            isRunning = true;
            //Be sure to set the _lastTickTime to be now
            _lastTickTime = DateTime.Now.TimeOfDay;
            while (_simManager.isRunning)
            {
                _deltaTime = (DateTime.Now.TimeOfDay - _lastTickTime).TotalMilliseconds;

                //Time accumulator must accumulate the time between updates, _deltaTime tells us the time between them.
                _timeAccumulator += _deltaTime;
                //If we have reached equal or more time as _tickInterval we must update.
                //We need to convert our _tickInterval of ms, to a seconds value
                if (_timeAccumulator >= _tickInterval)
                {
                    //_deltaTime should be the time between each update
                    Update(_deltaTime);
                    _lastTickTime = DateTime.Now.TimeOfDay;
                    _timeAccumulator -= _tickInterval;
                }
                //Add amount of ticks passed to _timeAccumulator
                _timeAccumulator += _tickInterval;
            }
            _simManager.ProduceStatistics();
        }
        public void Update(double deltaTime)
        {
            _simManager.Update(deltaTime);
        }

    }
}