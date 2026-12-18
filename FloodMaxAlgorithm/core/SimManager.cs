using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
namespace FloodMaxAlgorithm.core
{
    public class SimManager
    {

        private List<Node> _nodes = new List<Node>();
        /// <summary>
        /// Defines the resolution of the simulation by way of providing the timing of each simulation tick in real time ms
        /// </summary>
        private int _tickInterval;
        private int _networkDiameter;
        private int _uidCounter = 1;
        private int _round = 0;
        public bool isRunning = false;

        public int SimulationResolution
        {
            get => _tickInterval;
            set
            {
                if (value >= 1000) _tickInterval = 1000;
                else if (value <= 0) _tickInterval = 0;
                else _tickInterval = value;
            }
        }

        public SimManager(int networkDiameter, params List<Node> nodes)
        {
            _networkDiameter = networkDiameter;
            _nodes = nodes;
        }
        public void StartSimulation()
        {
            isRunning = true;
            Update();
        }
        public void InitialiseNodes()
        {
            foreach (Node node in _nodes)
            {
                node.CreateFloodMaxElectionTask(new FloodMaxElectionTask(_uidCounter++));
            }
        }
        public void Update()
        {
            while (isRunning)
            {
                _round++;
                StepSimulation();
            }
            ProduceStatistics();
        }
        public void StepSimulation()
        {
            foreach (Node node in _nodes)
            {
                isRunning = node.TickUpdate(_round, _networkDiameter);
                if (!isRunning) break;
            }
        }
        private void ProduceStatistics()
        {
            string statString = "";
            foreach (Node node in _nodes)
            {
                statString += $"Node {node.FloodMaxElectionTask.UID}, Leader: {node.FloodMaxElectionTask.IsLeader}\n";
            }
            statString += $"Rounds: {_round}";
            Console.WriteLine(statString);
        }
    }
}