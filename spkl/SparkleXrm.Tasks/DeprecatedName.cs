using System;
using System.Linq;

namespace SparkleXrm.Tasks
{
    /// <summary>
    /// Builds registration names for plugin types, workflow activities and steps whose class is marked with <see cref="ObsoleteAttribute"/>.
    /// </summary>
    public static class DeprecatedName
    {
        public const string Prefix = "[Deprecated] ";

        /// <summary>
        /// Returns <paramref name="name"/> with the deprecated prefix when <paramref name="deprecated"/> is true, otherwise without it.
        /// An existing prefix is never doubled.
        /// </summary>
        public static string Apply(string name, bool deprecated)
        {
            if (name == null)
                return null;

            var baseName = Strip(name);
            return deprecated ? Prefix + baseName : baseName;
        }

        /// <summary>
        /// Removes the deprecated prefix from <paramref name="name"/> if present.
        /// </summary>
        public static string Strip(string name)
        {
            if (name == null)
                return null;

            while (name.StartsWith(Prefix, StringComparison.Ordinal))
            {
                name = name.Substring(Prefix.Length);
            }
            return name;
        }

        /// <summary>
        /// True when the type itself carries <see cref="ObsoleteAttribute"/>. Works with types loaded into a MetadataLoadContext.
        /// </summary>
        public static bool IsObsolete(Type type)
        {
            return type.GetCustomAttributesData().Any(a => a.AttributeType.FullName == typeof(ObsoleteAttribute).FullName);
        }
    }
}
