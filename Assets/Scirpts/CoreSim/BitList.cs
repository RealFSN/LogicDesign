using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DigitalLogicCore.Core
{
    public sealed class BitList : IEquatable<BitList>, IEnumerable<bool>
    {
        private const int BITS_PER_BYTE = 8;

        private byte[] _array;
        private int _bitLength;

        public int Length => _bitLength;

        public BitList()
        {
            _array = new byte[1];
        }

        public BitList(int length)
        {
            _array = new byte[length];
            _bitLength = length;
        }

        public BitList(bool[] values)
        {
            _bitLength = values.Length;
            _array = new byte[(int)Math.Ceiling((float)_bitLength / BITS_PER_BYTE)];

            for (int i = 0; i < values.Length; i++)
            {
                SetBit(values[i], i);
            }
        }

        public bool this[int index]
        {
            get => GetBit(index);
            set => SetBit(value, index);
        }

        public void SetBit(bool value, int index)
        {
            if (index >= _bitLength)
            {
                throw new ArgumentOutOfRangeException();
            }

            int byteIndex = index / BITS_PER_BYTE;
            int bitIndex = index % BITS_PER_BYTE;

            ref byte byteToModify = ref _array[byteIndex];
            byte mask = (byte)(1 << bitIndex);

            if (value)
            {
                byteToModify |= mask;
            }
            else
            {
                byteToModify &= (byte)~mask;
            }
        }

        public bool GetBit(int index)
        {
            if (index >= _bitLength)
            {
                throw new ArgumentOutOfRangeException();
            }

            int byteIndex = index / BITS_PER_BYTE;
            int bitIndex = index % BITS_PER_BYTE;

            byte byteToRead = _array[byteIndex];
            byte mask = (byte)(1 << bitIndex);

            byteToRead &= mask;

            if (byteToRead == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public void AddBit(bool value)
        {
            if (_bitLength >= _array.Length * BITS_PER_BYTE)
            {
                ResizeArray();
            }

            int byteIndex = _bitLength / BITS_PER_BYTE;
            int bitIndex = _bitLength % BITS_PER_BYTE;
            ref byte byteToModify = ref _array[byteIndex];

            byte mask = (byte)(1 << bitIndex);

            if (value)
            {
                byteToModify |= mask;
            }
            else
            {
                byteToModify &= (byte)~mask;
            }

            _bitLength++;
        }

        public void RemoveLastBit()
        {
            _bitLength--;
        }

        private void ResizeArray()
        {
            Array.Resize(ref _array, _array.Length * 2);
        }

        public bool Equals(BitList other)
        {
            if (other is null)
            {
                throw new ArgumentNullException();
            }

            if (_bitLength != other._bitLength)
            {
                return false;
            }

            // quickly check bytes that are full
            for (int i = 0; i < _array.Length; i++)
            {
                if (i != _array.Length - 1 || _bitLength % BITS_PER_BYTE == 0)
                {
                    if (_array[i] != other._array[i])
                        return false;
                }
            }

            int remainingBits = _bitLength % BITS_PER_BYTE;
            // if the last byte isn't fully utilized then check the equality bitwise.
            if (_bitLength % BITS_PER_BYTE != 0)
            {
                byte mask = (byte)((1 << remainingBits) - 1);

                byte num1 = (byte)(_array[^1] & mask);
                byte num2 = (byte)(other._array[^1] & mask);

                if (num1 != num2)
                    return false;
            }

            return true;
        }

        public override bool Equals(object obj) 
            => obj is BitList other && Equals(other);

        public override int GetHashCode()
        {
            int hash = _bitLength;

            int fullBytes = _bitLength / 8;

            for (int i = 0; i < fullBytes; i++)
            {
                hash = HashCode.Combine(hash, _array[i]);
            }

            int usedBits = _bitLength % 8;
            if (usedBits != 0)
            {
                int lastByteIndex = fullBytes;

                byte mask = (byte)((1 << usedBits) - 1);
                byte lastByteMasked = (byte)(_array[lastByteIndex] & mask);

                hash = HashCode.Combine(hash, lastByteMasked);
            }

            return hash;
        }

        public IEnumerator<bool> GetEnumerator()
        {
            for (int i = 0; i < _bitLength; i++)
            {
                yield return GetBit(i);
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
