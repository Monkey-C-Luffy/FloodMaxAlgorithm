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
        public readonly int UID;
        public bool IsLeader { get => _isLeader; private set => _isLeader = value; }
        public FloodMaxElectionTask(int uid)
        {
            //Unique ID set on instantiation only
            UID = uid;
            _maxUID = UID;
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
                //Essentially skipping actual sending and making it so each neighbour gets to instantly receive our _maxUID
                neighbour.FloodMaxElectionTask.ReceiveMessage(_maxUID);
            }
            if (_otherUIDs.Count > 0) _maxUID = Math.Max(_maxUID, _otherUIDs.Max());
            return true;
        }
        public void ReceiveMessage(int maxUID)
        {
            _otherUIDs.Add(maxUID);
        }
    }
}