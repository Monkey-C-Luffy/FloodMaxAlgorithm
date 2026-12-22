using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace FloodMaxAlgorithm.core
{
    public class NetworkGenerator
    {
        const int MIN_LINK_COUNT = 1;
        const int MIN_NODE_COUNT = 1;
        private int _networkDiameter;
        private List<Node> _generatedNodes = new List<Node>();

        public List<Node> GeneratedNodes { get => _generatedNodes; private set => _generatedNodes = value; }
        public int NetworkDiameter { get => _networkDiameter; private set => _networkDiameter = value; }

        /// <summary>
        /// Generates a network based on given parameters
        /// </summary>
        /// <param name="randomAmountOfLinks">Wether to have a set desired amount of links for ALL nodes, or random</param>
        /// <param name="nodeCount">The node count to generate</param>
        /// <param name="maxDesiredLinks">The MAX number of links in the network(is exact for every node if randomAmountOfLinks is false)</param> 
        public void GenerateRandomNetwork(int nodeCount, int maxDesiredLinks, bool randomAmountOfLinks = false)
        {
            if (nodeCount < MIN_NODE_COUNT)
            {
                Console.WriteLine($"Cannot generate network with {nodeCount} nodes, generating network with {MIN_NODE_COUNT} instead!");
                nodeCount = MIN_LINK_COUNT;
            }
            if (maxDesiredLinks < MIN_LINK_COUNT)
            {
                Console.WriteLine($"Cannot generate network with {maxDesiredLinks} nodes, generating network with {MIN_LINK_COUNT} instead!");
                maxDesiredLinks = MIN_LINK_COUNT;
            }
            List<Node> neighbours = new List<Node>();
            Random random = new Random((int)DateTime.Now.TimeOfDay.TotalSeconds);
            int linksAmount = maxDesiredLinks;
            //Clean existing _generatedNodes
            GeneratedNodes.Clear();
            //Create Nodes
            for (int i = 0; i < nodeCount; i++)
            {
                GeneratedNodes.Add(new Node($"Node {i}"));
            }
            int neighbourIndex = 0;
            int roll = 0;
            Node currentNode = null;
            //TODO Make guard clauses for the MIN counts
            //Link each node
            for (int i = 0; i < GeneratedNodes.Count; i++)
            {
                currentNode = GeneratedNodes[i];
                neighbours = new List<Node>();
                if (randomAmountOfLinks) linksAmount = random.Next(MIN_LINK_COUNT, maxDesiredLinks);
                if (currentNode.Neighbours.Count > linksAmount) continue;
                for (int j = 0; j < linksAmount - currentNode.Neighbours.Count; j++)
                {
                    roll = random.Next(0, GeneratedNodes.Count - 1);
                    //Pick a random index(other node index) that is not the index of this current node
                    //We ensure that current node also doesnt contain the node with index at the generated roll
                    while (roll == i || currentNode.Neighbours.Contains(GeneratedNodes[roll]))
                    {
                        roll = random.Next(0, GeneratedNodes.Count - 1);
                    }
                    neighbourIndex = roll;
                    //Add that neighbour to the neighbour for the current node
                    neighbours.Add(GeneratedNodes[neighbourIndex]);
                }
                //Provide the picked neighbours
                currentNode.DiscoverNeighbours(neighbours.ToHashSet());
                //Notify neighbours, that WE, the current node are their neighbours
                foreach (Node neighbour in neighbours)
                {
                    neighbour.DiscoverNeighbours(currentNode);
                }
            }
            CalculateNetworkDiameter(GeneratedNodes);
        }

        private void CalculateNetworkDiameter(List<Node> nodes)
        {
            //Traverse the network paths
            Dictionary<Node, int> shortestNodePairPaths = new Dictionary<Node, int>();
            Node currentNode;
            Node targetNode;
            //For each node, we wanna see the path towards a TARGET node
            for (int i = 0; i < _generatedNodes.Count; i++)
            {
                currentNode = _generatedNodes[i];
                for (int j = 0; j < _generatedNodes.Count; j++)
                {
                    targetNode = _generatedNodes[j];
                    if (targetNode.NodeName == currentNode.NodeName) continue;

                    Console.WriteLine(TraverseNetwork(currentNode, currentNode, targetNode));
                }
            }
        }
        private int TraverseNetwork(Node previousNode, Node currentNode, Node targetNode, int length = -1)
        {
            length++;
            if (currentNode.NodeName == targetNode.NodeName) return length;
            else
            {
                foreach (Node neighbour in currentNode.Neighbours)
                {
                    if (previousNode.NodeName == neighbour.NodeName) continue;
                    length = TraverseNetwork(currentNode, neighbour, targetNode, length);
                }
            }
            return length;
        }
    }
}