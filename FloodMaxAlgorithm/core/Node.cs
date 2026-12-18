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

        public Node(string nodeName)
        {
            _nodeName = nodeName;
        }
        public void DiscoverNeighbours(params List<Node> neighbours)
        {
            _neighbours = neighbours;
        }
        public void CreateFloodMaxElectionTask(FloodMaxElectionTask task)
        {
            FloodMaxElectionTask = task;
        }
        public bool TickUpdate()
        {
            return RunTask();
        }

        private bool RunTask()
        {
            return FloodMaxElectionTask.RunAlgorithm(_neighbours);
        }
    }
}