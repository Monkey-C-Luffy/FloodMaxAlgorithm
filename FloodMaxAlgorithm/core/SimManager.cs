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
        private Dictionary<FloodMaxElectionTask, bool> _runningFloodMaxElectionTasks = new Dictionary<FloodMaxElectionTask, bool>();
        private int _networkDiameter;
        private Queue<int> _randomUIDQueue = new Queue<int>();
        public bool isRunning;
        public int NetworkDiameter { get => _networkDiameter; private set => _networkDiameter = value; }
        public List<Node> Nodes = new List<Node>();
        public SimManager(int networkDiameter, params List<Node> nodes)
        {
            NetworkDiameter = networkDiameter;
            _nodes = nodes;
        }

        public void AssignRandomTasks(int seed = -1, int minUID = 1, int maxUID = 1000)
        {
            //Pick random UIDs
            PickRandomUIDs(seed, minUID, maxUID);
            AssignNodeTasks();
        }
        private void AssignNodeTasks()
        {
            //For each node, consume the produced random UIDs in _randomUIDQueue and assign them to a new task
            foreach (Node node in _nodes)
            {
                node.CreateFloodMaxElectionTask(_randomUIDQueue.Dequeue(), _networkDiameter);
            }
        }

        private void PickRandomUIDs(int seed = -1, int minUID = 1, int maxUID = 1000)
        {
            //If seed was not provided, assign it a different value based on TotalSeconds 
            if (seed == -1) seed = (int)DateTime.Now.TimeOfDay.TotalSeconds;
            Random _random = new Random(seed);
            int roll;
            //Ensure the queue of UIDs to be added to tasks is same count as nodes, if it grows more, shouldnt matter,
            //since we consume on UID for each node up to _nodes.Count()
            //Keep running the While loop till the _uidQueue reaches or surpasses the _nodes.Count
            while (_randomUIDQueue.Count < _nodes.Count)
            {
                //Pick a random roll value for the UID
                roll = _random.Next(minUID, maxUID);
                //If it is unique, add it to the _uidQueue
                if (!_randomUIDQueue.Contains(roll)) _randomUIDQueue.Enqueue(roll);
            }
        }

        public void Update()
        {
            StepSimulation();
        }
        public void StepSimulation()
        {
            foreach (Node node in _nodes)
            {
                node.TickUpdate();
            }
            if (!CheckTasksRunning()) isRunning = false;
        }

        private bool CheckTasksRunning()
        {
            foreach (Node node in _nodes)
            {
                //If ANY task is running, we will return true
                if (node.FloodMaxElectionTask.IsRunning) return true;
            }
            //If the above condition is not true for all tasks, then no task is running, return false
            return false;
        }

        public void ProduceStatistics(bool verbose)
        {
            Node electedLeaderNode = null;
            int totalTransmissionCount = 0;

            string statString = $"{new string('+', 14)}NETWORK PARAMETERS{new string('+', 14)}\n";
            statString += $"Network Diameter: {NetworkDiameter}, Number of Nodes: {_nodes.Count}\n";
            statString += $"Rounds: {_networkDiameter}\n";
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