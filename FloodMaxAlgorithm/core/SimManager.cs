using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using System.Threading.Channels;
namespace FloodMaxAlgorithm.core
{
    public class SimManager
    {

        private List<Node> _nodes = new List<Node>();
        /// <summary>
        /// Defines the resolution of the simulation by way of providing the timing of each simulation tick in real time ms
        /// </summary>
        private int _networkDiameter;
        private Queue<int> _uidQueue = new Queue<int>();
        private int _round = 0;
        public bool isRunning;

        public int NetworkDiameter { get => _networkDiameter; private set => _networkDiameter = value; }
        public int Round { get => _round; private set => _round = value; }
        public List<Node> Nodes = new List<Node>();
        public SimManager(int networkDiameter, params List<Node> nodes)
        {
            NetworkDiameter = networkDiameter;
            _nodes = nodes;
        }

        public void InitialiseNodes(bool assignRandomTasks, int minUID = 1, int maxUID = 1000)
        {
            if (assignRandomTasks)
            {
                PickUIDs(minUID, maxUID);
                AssignNodeTasks();
            }
            foreach (Node node in _nodes)
            {
                //Inject this SimManager to all the nodes.
                node.SetSimManger(this);
            }
        }
        public void AssignNodeTasks()
        {
            foreach (Node node in _nodes)
            {
                node.CreateFloodMaxElectionTask(_uidQueue.Dequeue());
            }
        }

        private void PickUIDs(int minUID, int maxUID)
        {
            Random _random = new Random((int)DateTime.Now.TimeOfDay.TotalSeconds);
            int roll;
            //Ensure the queue of UIDs to be added to tasks is same count as nodes, if it grows more, shouldnt matter,
            //since we consume on UID for each node up to _nodes.Count()
            while (_uidQueue.Count < _nodes.Count)
            {
                roll = _random.Next(minUID, maxUID);
                if (!_uidQueue.Contains(roll)) _uidQueue.Enqueue(roll);
            }
        }

        public void Update(double deltaTime)
        {
            Round++;
            StepSimulation();
        }
        public void StepSimulation()
        {
            foreach (Node node in _nodes)
            {
                isRunning = node.TickUpdate();
                if (!isRunning) break;
            }
        }
        public void ProduceStatistics(bool verbose)
        {
            Node electedLeaderNode = null;
            int totalTransmissionCount = 0;
            string statString = $"{new string('+', 14)}NETWORK PARAMETERS{new string('+', 14)}\n";
            statString += $"Network Diameter: {NetworkDiameter}, Number of Nodes: {_nodes.Count}\n";
            statString += $"Rounds: {Round}\n";
            statString += $"{new string('+', 14)}NODE PARAMETERS{new string('+', 17)}\n";
            foreach (Node node in _nodes)
            {
                statString += $"Node \"{node.NodeName}\" running FloodMax Task with UID: {node.FloodMaxElectionTask.UID}\n";

                statString += $"Task Leader Status: {node.FloodMaxElectionTask.IsLeader}\n";
                if (node.FloodMaxElectionTask.IsLeader) electedLeaderNode = node;
                statString += $"{new string('=', 46)}\n";
                totalTransmissionCount += node.FloodMaxElectionTask.TotalTransmissionCount;
                if (verbose) node.FloodMaxElectionTask.ProduceStatistics();
            }
            statString += $"{new string('+', 21)}RESULTS{new string('+', 21)}\n";
            statString += $"Elected Leader Node: \"{electedLeaderNode.NodeName}\", FloodMaxTask UID: {electedLeaderNode.FloodMaxElectionTask.UID}\n";

            statString += $"{new string('+', 15)}NETWORK STATISTICS{new string('+', 16)}\n";
            statString += $"TotalTransmissionCount: {totalTransmissionCount}";
            Console.WriteLine(statString);
        }
    }
}