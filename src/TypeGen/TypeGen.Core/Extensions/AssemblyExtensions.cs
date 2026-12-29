using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using TypeGen.Core.Validation;

namespace TypeGen.Core.Extensions
{
    public static class AssemblyExtensions
    {
        /// <summary>
        /// Gets all types that can be loaded from an assembly.
        /// Source: http://stackoverflow.com/questions/11915389/assembly-gettypes-throwing-an-exception
        /// </summary>
        /// <param name="assembly"></param>
        /// <returns></returns>
        public static IEnumerable<Type> GetLoadableTypes(this Assembly assembly)
        {
            Requires.NotNull(assembly, nameof(assembly));

            try
            {
                return assembly.DefinedTypes
                    .Where(ti => ti != null && (ti.Namespace != null || IsLoadableGlobalType(ti)))
                    .Select(ti => ti.AsType());
            }
            catch (ReflectionTypeLoadException e)
            {
                IEnumerable<Type> types = e.Types.Where(t => t != null);

                if (!types.Any()) throw new AssemblyResolutionException($"Could not resolve assembly '{assembly.FullName}'", e);

                return types;
            }
        }

        private static bool IsLoadableGlobalType(TypeInfo type)
        {
            try
            {
                // Anonymous types also have a null namespace.
                return !type.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false);
            }
            catch (FileNotFoundException)
            {
                // SDK-generated types can reference attributes unavailable to the CLI.
                return false;
            }
        }
    }
}
