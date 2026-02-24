namespace BookLibrary.Architecture.Facts;

using System.IO;
using ArchUnitNET.Loader;

internal static class SystemArchitecture
{
    public static readonly ArchUnitNET.Domain.Architecture BookLibraryArchitecture = new ArchLoader()
        .LoadAssemblies(GetAllAssemblies())
        .Build();

    private static System.Reflection.Assembly[] GetAllAssemblies() =>
        Directory
            .GetFiles(AppDomain.CurrentDomain.BaseDirectory, "BookLibrary.*.dll")
            .Select(System.Reflection.Assembly.LoadFrom)
            .Where(a => a != typeof(SystemArchitecture).Assembly)
            .ToArray();
}
