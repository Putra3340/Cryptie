using System;
using System.Collections.Generic;
using System.Text;

namespace Cryptie
{
    public static class StaticBinding
    {
        public static SecurityVault SecurityVault { get; set; } = new();
    }
}
