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
            //In essence make believe, the Node cannot actually discover its immediate neigbours
            //We provide them through this function to the node
            _neighbours = neighbours;
        }
        public void CreateFloodMaxElectionTask(int uid, int networkDiameter)
        {
            FloodMaxElectionTask = new FloodMaxElectionTask(NodeName, uid, networkDiameter);
        }
        public bool TickUpdate()
        {
            //As a ticked simulator, this is the function that ticks each time the main
            //SimRunner updates, in this algorithm there's one thing, to RunTask
            return RunTask();
        }

        private bool RunTask()
        {
            //This runs our algorithm of FloodMaxElectionTask
            return FloodMaxElectionTask.RunElectionAlgorithm(_neighbours);
        }
    }
}