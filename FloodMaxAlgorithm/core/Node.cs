using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FloodMaxAlgorithm.core
{
    public class Node
    {
        private string _nodeName;
        private FloodMaxElectionTask _floodMaxElectionTask;
        private List<Node> _neighbours = new List<Node>();

        public FloodMaxElectionTask FloodMaxElectionTask { get => _floodMaxElectionTask; private set => _floodMaxElectionTask = value; }
        public string NodeName { get => _nodeName; private set => _nodeName = value; }

        public Node(string nodeName)
        {
            NodeName = nodeName;
        }
        public void DiscoverNeighbours(params List<Node> neighbours)
        {
            _neighbours = neighbours;
        }
        public void CreateFloodMaxElectionTask(FloodMaxElectionTask task)
        {
            FloodMaxElectionTask = task;
        }
        public bool TickUpdate(int round, int networkDiameter)
        {
            return RunTask(round, networkDiameter);
        }

        private bool RunTask(int round, int networkDiameter)
        {
            return FloodMaxElectionTask.RunAlgorithm(round, networkDiameter, _neighbours);
        }
    }
}