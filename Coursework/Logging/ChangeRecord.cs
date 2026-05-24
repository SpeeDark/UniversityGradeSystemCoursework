// Logging/ChangeRecord.cs
using System.Runtime.InteropServices;

namespace Coursework.Logging
{
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    public struct ChangeRecord
    {
        public long TimestampTicks;  // 8 байт, смещение 0
        public int EntityId;         // 4 байта, смещение 8
        public ChangeType Type;      // 1 байт, смещение 12
        public ModelType Model;      // 1 байт, смещение 13
        // padding 2 байта в конце (чтобы размер был кратен Pack = 4)

        public override string ToString()
        {
            var date = new DateTime(TimestampTicks, DateTimeKind.Utc).ToLocalTime();
            return $"[{date:yyyy-MM-dd HH:mm:ss}] {Type} {Model} (ID: {EntityId})";
        }
    }
}
