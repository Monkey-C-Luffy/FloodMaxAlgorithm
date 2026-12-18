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

        public int TickInterval
        {
            get => _tickInterval;
            set
            {
                _tickInterval = value;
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
                Thread.Sleep(_tickInterval);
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
            Node electedLeaderNode = null;
            string statString = $"{new string('+', 14)}NETWORK PARAMETERS{new string('+', 14)}\n";
            statString += $"Network Diameter: {_networkDiameter}, Number of Nodes: {_nodes.Count}\n";
            statString += $"Rounds: {_round}\n";
            statString += $"{new string('+', 14)}NODE PARAMETERS{new string('+', 17)}\n";
            foreach (Node node in _nodes)
            {
                statString += $"Node \"{node.NodeName}\" running FloodMax Task with UID: {node.FloodMaxElectionTask.UID}\n";

                statString += $"Task Leader Status: {node.FloodMaxElectionTask.IsLeader}\n";
                if (node.FloodMaxElectionTask.IsLeader) electedLeaderNode = node;
                statString += $"{new string('=', 46)}\n";
            }
            statString += $"{new string('+', 21)}RESULTS{new string('+', 21)}\n";
            statString += $"Elected Leader Node: \"{electedLeaderNode.NodeName}\", FloodMaxTask UID: {electedLeaderNode.FloodMaxElectionTask.UID}";
            Console.WriteLine(statString);
        }
    }
}