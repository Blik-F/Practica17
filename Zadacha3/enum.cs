using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha3
{
    internal class Enum
    {
        [Flags]
        public enum FileAccess
        {
            None = 0,
            Read = 1,
            Write = 2,
            Execute = 4
        }

        public struct File
        {
            public FileAccess Permissions { get; set; }

            public bool CanRead() => Permissions.HasFlag(FileAccess.Read);
            public bool CanWrite() => Permissions.HasFlag(FileAccess.Write);
        }
    }
}
