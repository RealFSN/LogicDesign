using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalLogicCore.Core
{
    public abstract class Chip
    {
        public int ChipID { get; set; }
        public string Name { get; set; }
        public List<Node> InputNodes { get; set; } = new();
        public List<Node> OutputNodes { get; set; } = new();

        public BitList ReadInput()
        {
            BitList result = new BitList(InputNodes.Count);
            for (int i = 0; i < InputNodes.Count; i++)
            {
                result[i] = InputNodes[i].Signal == Signal.High;
            }
            return result;
        }

        public void WriteOutput(BitList output)
        {
            if (output.Length != OutputNodes.Count)
                throw new ArgumentOutOfRangeException();

            for (int i = 0; i < OutputNodes.Count; i++)
            {
                Signal signalToSend = output[i] ? Signal.High : Signal.Low;
                OutputNodes[i].SendSignal(signalToSend);
            }
        }

        public abstract void Update(float deltaTime);
    }
}
