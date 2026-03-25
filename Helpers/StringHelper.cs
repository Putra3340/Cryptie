using System;
using System.Collections.Generic;
using System.Text;

namespace Cryptie.Helpers
{
    public static class StringHelper
    {
        public static string ReplaceByEmpty(this string seq, string charlist)
        {
            foreach (var x in charlist)
            {
                seq = seq.Replace(x.ToString(), "");
            }
            return seq;
        }
    }
}
