using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalLogicCore.Core
{
    public class SimulatedChip : Chip
    {
        private Simulation _simulation;

        public SimulatedChip(List<Chip> chips, List<Node> nodes, List<Node> inputNodes, List<Node> outputNodes)
        {
            InputNodes = inputNodes;
            OutputNodes = outputNodes;

            _simulation = new Simulation(chips, nodes, inputNodes, outputNodes);
        }

        public override void Update(float deltaTime)
        {
            _simulation.Update(deltaTime);
        }
    }
}
