using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FloodMaxAlgorithm.core
{
    public class Node
    {
        private Queue<FloodMaxElectionTask> _tasksQueue = new Queue<FloodMaxElectionTask>();
        public Node()
        {

        }
        public void QueueTask(FloodMaxElectionTask task)
        {
            _tasksQueue.Enqueue(task);
        }
    }
}