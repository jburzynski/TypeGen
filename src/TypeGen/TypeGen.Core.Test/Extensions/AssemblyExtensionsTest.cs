using TypeGen.Core.Extensions;
using TypeGen.Core.Metadata;
using TypeGen.Core.TypeAnnotations;
using Xunit;

[ExportTsClass]
internal class GlobalNamespaceModel { }

namespace TypeGen.Core.Test.Extensions
{
    public class AssemblyExtensionsTest
    {
        [Fact]
        public void GetLoadableTypes_IncludesExportedTypesInTheGlobalNamespace()
        {
            var type = typeof(GlobalNamespaceModel);
            var exportedTypes = type.Assembly.GetLoadableTypes()
                .GetExportMarkedTypes(new AttributeMetadataReader());

            Assert.Contains(type, exportedTypes);
        }

        [Fact]
        public void GetLoadableTypes_SkipsAnonymousTypes()
        {
            var anonymousType = new { Id = 1 }.GetType().GetGenericTypeDefinition();

            Assert.DoesNotContain(anonymousType, anonymousType.Assembly.GetLoadableTypes());
        }
    }
}
