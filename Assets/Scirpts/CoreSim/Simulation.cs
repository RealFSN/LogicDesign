using System;
using System.Collections;
using System.Collections.Generic;
using System.Timers;

namespace DigitalLogicCore.Core
{
    public sealed class Simulation
    {
        private List<Node> _inputNodes;
        private List<Node> _outputNodes;

        private List<Chip> _chips;
        private List<Node> _nodes;

        public Simulation(List<Chip> chips, List<Node> nodes, List<Node> inputNodes, List<Node> outputNodes)
        {
            _chips = chips;
            _nodes = nodes;
            _inputNodes = inputNodes;
            _outputNodes = outputNodes;
        }

        public void SendInput(BitList input)
        {
            if (input.Length != _inputNodes.Count)
            {
                throw new ArgumentOutOfRangeException();
            }

            for (int i = 0; i < input.Length; i++)
            {
                Signal signal = (input[i] == true) ? Signal.High : Signal.Low;
                _inputNodes[i].SendSignal(signal);
            }
        }

        public void Update(float deltaTime)
        {
            foreach (var chip in _chips)
            {
                chip.Update(deltaTime);
            }
        }

        public void AddChip(Chip chip)
        {
            if (!_chips.Contains(chip))
                _chips.Add(chip);
        }

        public void RemoveChip(Chip chip)
        {
            foreach (Node node in chip.InputNodes)
            {
                RemoveNode(node);
            }

            foreach (Node node in chip.OutputNodes)
            {
                RemoveNode(node);
            }

            chip.InputNodes.Clear();
            chip.OutputNodes.Clear();

            _chips.Remove(chip);
        }

        public void AddNode(Node node)
        {
            if (!_nodes.Contains(node)) 
                _nodes.Add(node);
        }

        public void RemoveNode(Node node)
        {
            if (node.ParentNode is not null)
                node.ParentNode.ChildNodes.Remove(node);

            foreach (Node child in node.ChildNodes)
            {
                child.ParentNode = null;
            }
        }

        public void ConnectNodes(Node from, Node to)
        {
            if (to.ParentNode == from && from.ChildNodes.Contains(to))
            {
                return;
            }

            if (to.ParentNode is not null)
            {
                to.ParentNode.ChildNodes.Remove(to);
            }

            to.ParentNode = from;
            from.ChildNodes.Add(to);
        }

        public void DisconnectNodes(Node parent, Node child)
        {
            if (child.ParentNode != parent && !parent.ChildNodes.Contains(child))
            {
                return;
            }

            parent.ChildNodes.Remove(child);
            child.ParentNode = null;
        }
    }
}
