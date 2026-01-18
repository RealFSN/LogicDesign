using System;
using System.Collections.Generic;

namespace DigitalLogicCore.Core
{
    public sealed class Node
    {
        public int NodeId { get; set; }
        public Node ParentNode { get; set; }
        public List<Node> ChildNodes = new();

        private Signal _signal;
        public Signal Signal
        {
            get => _signal;
            private set
            {
                _signal = value;
                OnSignalUpdated?.Invoke(this, _signal);
            }
        }

        public event EventHandler<Signal> OnSignalUpdated;

        public Node(int id, Node parent, List<Node> childNodes)
        {
            NodeId = id;
            ParentNode = parent;
            if (childNodes != null)
                ChildNodes = childNodes;
        }

        /// <summary>
        /// Will receive a signal and propagate the signal through all of its children and grandchildren and so on.
        /// </summary>
        /// <param name="signal">The signal received</param>
        public void SendSignal(Signal signal)
        {
            Stack<Node> stack = new Stack<Node>();
            stack.Push(this);

            while (stack.Count > 0)
            {
                Node node = stack.Pop();

                node.Signal = signal;

                foreach (Node child in node.ChildNodes)
                {
                    stack.Push(child);
                }
            }
        }
    }
}