using System;
using System.Collections.Generic;
using System.Text;

namespace BLB_Backend.Utils
{

    public static class ByteExtensions
    {
        public static bool AreEqual(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
                if (a[i] != b[i]) return false;
            return true;
        }
    }
}
