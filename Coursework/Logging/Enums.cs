// Logging/Enums.cs
namespace Coursework.Logging
{
    public enum ChangeType : byte
    {
        Insert = 1,
        Update = 2,
        Delete = 3
    }

    public enum ModelType : byte
    {
        Group = 1,
        Student = 2,
        Subject = 3,
        Grade = 4
    }
}
