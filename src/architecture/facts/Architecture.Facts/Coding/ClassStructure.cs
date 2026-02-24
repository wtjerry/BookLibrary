namespace BookLibrary.Architecture.Facts.Coding;

using ArchUnitNET.xUnit;
using Xunit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

public sealed class ClassStructure
{
    [Fact]
    public void AllClassesAndRecordsShouldBeSealed()
    {
        Classes()
            .That().AreNotAbstract()
            .Should().BeSealed()
            .Check(SystemArchitecture.BookLibraryArchitecture);
    }
}
