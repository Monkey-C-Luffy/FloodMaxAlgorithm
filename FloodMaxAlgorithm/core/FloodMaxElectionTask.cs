using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FloodMaxAlgorithm.core
{
    public class FloodMaxElectionTask

    {
        private int _maxUID;
        private bool _isLeader = false;
        private HashSet<int> _otherUIDs = new HashSet<int>();
        private Queue<string> _transmissionLog = new Queue<string>();
        public readonly int UID;
        public readonly Node ParentNode;
        public bool IsLeader { get => _isLeader; private set => _isLeader = value; }
        public FloodMaxElectionTask(Node parentNode, int uid)
        {
            //Unique ID set on instantiation only
            ParentNode = parentNode;
            UID = uid;
            _maxUID = UID;
            _transmissionLog.Enqueue($"--FloodMaxElectionTask Instantiation-- ParentNode {ParentNode.NodeName} UID {UID}");
        }
        public bool RunAlgorithm(int round, int networkDiameter, List<Node> neighbours)
        {
            //Check if we have reached round = _networkDiameter
            if (round == networkDiameter && _maxUID == UID)
            {
                IsLeader = true;
                return false;
            }
            foreach (Node neighbour in neighbours)
            {
                SendMessage(neighbour.FloodMaxElectionTask);
            }
            if (_otherUIDs.Count > 0) _maxUID = Math.Max(_maxUID, _otherUIDs.Max());
            return true;
        }
        private void SendMessage(FloodMaxElectionTask task)
        {
            //Implied sending
            _transmissionLog.Enqueue($"--Outbound Message-- Source: FloodMaxElectionTask (UID {UID}) Destination: FloodMaxElectionTask (UID {task.UID}\n");
            //Essentially skipping actual sending and making it so each neighbour gets to instantly receive our _maxUID
            task.ReceiveMessage(this, _maxUID);
        }
        public void ReceiveMessage(FloodMaxElectionTask task, int maxUID)
        {
            //Implied receiving
            _transmissionLog.Enqueue($"--Inbound Message-- Source: FloodMaxElectionTask (UID {task.UID} Destination: FloodMaxElectionTask (UID {UID})\n");
            _otherUIDs.Add(maxUID);
        }
    }
}