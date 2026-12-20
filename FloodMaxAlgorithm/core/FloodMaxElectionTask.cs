using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Threading.Tasks;

namespace FloodMaxAlgorithm.core
{
    public class FloodMaxElectionTask

    {
        private int _maxUID;
        private bool _isLeader = false;
        private HashSet<int> _otherUIDs = new HashSet<int>();
        private Queue<string> _outboundTransmissionLog = new Queue<string>();
        private Queue<string> _inboundTransmissionLog = new Queue<string>();
        public readonly int UID;
        public readonly Node ParentNode;
        public bool IsLeader { get => _isLeader; private set => _isLeader = value; }
        public FloodMaxElectionTask(Node parentNode, int uid)
        {
            //Unique ID set on instantiation only
            ParentNode = parentNode;
            UID = uid;
            _maxUID = UID;

            _outboundTransmissionLog.Enqueue($"--FloodMaxElectionTask Instantiation-- ParentNode \"{ParentNode.NodeName}\" UID {UID}\n");
            _outboundTransmissionLog.Enqueue($"--OutboundTransmissionLog Instantiation--\n");

            _inboundTransmissionLog.Enqueue($"--FloodMaxElectionTask Instantiation-- ParentNode \"{ParentNode.NodeName}\" UID {UID}\n");
            _inboundTransmissionLog.Enqueue($"--InboundTransmissionLog Instantiation--\n");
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
                SendMessage(neighbour.FloodMaxElectionTask, round);
            }
            if (_otherUIDs.Count > 0) _maxUID = Math.Max(_maxUID, _otherUIDs.Max());
            return true;
        }
        private void SendMessage(FloodMaxElectionTask task, int round)
        {
            //Implied sending
            _outboundTransmissionLog.Enqueue($"--Outbound Message-- Round: {round} Source: Node {ParentNode.NodeName} FloodMaxElectionTask UID {UID} | Destination: Node {task.ParentNode.NodeName} FloodMaxElectionTask UID {task.UID}\n");
            //Essentially skipping actual sending and making it so each neighbour gets to instantly receive our _maxUID
            task.ReceiveMessage(this, _maxUID, round);
        }
        public void ReceiveMessage(FloodMaxElectionTask task, int maxUID, int round)
        {
            //Implied receiving
            _inboundTransmissionLog.Enqueue($"--Inbound Message-- Round: {round} Source: Node {task.ParentNode.NodeName} FloodMaxElectionTask UID {task.UID} | Destination: Node {ParentNode.NodeName} FloodMaxElectionTask UID {UID}\n");
            _otherUIDs.Add(maxUID);
        }
        public int ProduceStatistics()
        {
            string statString = "";
            int inboundTransmissionCount = _inboundTransmissionLog.Count;
            int outboundTransmissionCount = _outboundTransmissionLog.Count;
            //First consume the _outboundTransmissionLog into statString
            statString += "--OutboundTransmissionLog--\n";
            while (_outboundTransmissionLog.Count > 0)
            {
                statString += _outboundTransmissionLog.Dequeue();
            }
            statString += $"OutboundTransmissionCount: {outboundTransmissionCount}\n";

            statString += "--InboundTransmissionLog--\n";
            //Then consume the _inboundTransmissiongLog into statString
            while (_inboundTransmissionLog.Count > 0)
            {
                statString += _inboundTransmissionLog.Dequeue();
            }
            statString += $"InboundTransmissionCount: {inboundTransmissionCount}\n";

            Console.WriteLine(statString);
            //We return the communications for statistics, to notify how many messages this FloodMaxElectionTask sent.
            return inboundTransmissionCount + outboundTransmissionCount;
        }
    }
}