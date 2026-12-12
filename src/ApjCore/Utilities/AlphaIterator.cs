using System;
using System.Collections;
using System.Collections.Generic;

namespace ApjCore.Utilitaire
{
    /// <summary>Portage de utilitaire.AlphaIterator.</summary>
    public class AlphaIterator : IEnumerator<string>
    {
        private readonly int maxIndex;
        private int index;
        private readonly char[] alphabet;

        public AlphaIterator()
            : this(int.MaxValue)
        {
        }

        public AlphaIterator(int maxIndex)
            : this(maxIndex, "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray())
        {
        }

        public AlphaIterator(char[] alphabet)
            : this(int.MaxValue, alphabet)
        {
        }

        public AlphaIterator(int maxIndex, char[] alphabet)
        {
            this.maxIndex = maxIndex;
            this.alphabet = alphabet;
            this.index = 1;
        }

        public string Current { get; private set; }

        object IEnumerator.Current { get { return Current; } }

        public bool MoveNext()
        {
            if (index < maxIndex)
            {
                Current = AlphaUtils.indexToColumnItr(index++, alphabet);
                return true;
            }
            return false;
        }

        public void Reset()
        {
            index = 1;
            Current = null;
        }

        public bool hasNext()
        {
            return index < maxIndex;
        }

        public string next()
        {
            return AlphaUtils.indexToColumnItr(index++, alphabet);
        }

        public void remove()
        {
            throw new NotSupportedException("Not supported yet.");
        }

        public void Dispose()
        {
        }
    }
}
