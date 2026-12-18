using System.Reflection;
using FloodMaxAlgorithm.core;
namespace FloodMaxAlgorithm
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Entry to Algorithm");
            Node node2 = new Node("Node2");
            node2.CreateFloodMaxElectionTask(
                new FloodMaxElectionTask(2)
            );
            Node node3 = new Node("Node3");
            node3.CreateFloodMaxElectionTask(
                new FloodMaxElectionTask(3)
            );
            Node node4 = new Node("Node4");
            node4.CreateFloodMaxElectionTask(
                new FloodMaxElectionTask(4)
            );
            Node node9 = new Node("Node9");
            node9.CreateFloodMaxElectionTask(
                new FloodMaxElectionTask(9)
            );
            Node node6 = new Node("Node6");
            node6.CreateFloodMaxElectionTask(
                new FloodMaxElectionTask(6)
            );
            Node node7 = new Node("Node7");
            node7.CreateFloodMaxElectionTask(
                new FloodMaxElectionTask(7)
            );
            //Fully Connected Network
            node2.DiscoverNeighbours(node3, node6, node7);
            node3.DiscoverNeighbours(node2, node4, node9, node6);
            node4.DiscoverNeighbours(node3, node9);
            node9.DiscoverNeighbours(node3, node4, node6);
            node6.DiscoverNeighbours(node9, node3, node2, node7);
            node7.DiscoverNeighbours(node2, node6);

            SimManager simManager = new SimManager(3, node2, node3, node4, node9, node6, node7);
            simManager.SimulationResolution = 20;
            //simManager.InitialiseNodes();
            simManager.StartSimulation();
        }
    }
}