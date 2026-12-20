using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FloodMaxAlgorithm.core
{
    public class Node
    {
        private string _nodeName;
        private SimManager _simManager;
        private FloodMaxElectionTask _floodMaxElectionTask;
        private List<Node> _neighbours = new List<Node>();

        public FloodMaxElectionTask FloodMaxElectionTask { get => _floodMaxElectionTask; private set => _floodMaxElectionTask = value; }
        public string NodeName { get => _nodeName; private set => _nodeName = value; }
        public SimManager SimManager { get => _simManager; private set => _simManager = value; }

        public Node(string nodeName)
        {
            NodeName = nodeName;
        }
        public void SetSimManger(SimManager simManager)
        {
            SimManager = simManager;
        }
        public void DiscoverNeighbours(params List<Node> neighbours)
        {
            _neighbours = neighbours;
        }
        public void CreateFloodMaxElectionTask(int uid)
        {
            FloodMaxElectionTask = new FloodMaxElectionTask(this, uid);
        }
        public bool TickUpdate()
        {
            return RunTask();
        }

        private bool RunTask()
        {
            return FloodMaxElectionTask.RunAlgorithm(_simManager.Round, _simManager.NetworkDiameter, _neighbours);
        }
    }
}