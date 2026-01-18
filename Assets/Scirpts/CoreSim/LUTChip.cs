using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace DigitalLogicCore.Core
{
    public sealed class LUTChip : Chip
    {
        private Dictionary<BitList, BitList> _table;
        private BitList _prevInputs;

        public LUTChip(
            int id,
            string name,
            Dictionary<BitList, BitList> lookupTable,
            List<Node> inputNodes,
            List<Node> outputNodes)
        {
            Name = name;
            _table = lookupTable;
            InputNodes = inputNodes;
            OutputNodes = outputNodes;
            ChipID = id;
        }

        public override void Update(float deltaTime)
        {
            BitList inputs = ReadInput();
            BitList output = _table[inputs];
            _prevInputs = inputs;
            WriteOutput(output);
        }
    }
}
