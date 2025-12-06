using System;

namespace Utils.Serialization.Json
{
    /// <summary>
    /// Marks a property or field to be ignored by NavJson serialization and deserialization.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
    public sealed class NavJsonIgnoreAttribute : Attribute
    {
    }
}