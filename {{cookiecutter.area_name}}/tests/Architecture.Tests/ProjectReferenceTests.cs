{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
using System.Xml.Linq;

namespace {{ns}}.Architecture.Tests;

/// <summary>Checks the references between projects. New projects are covered without changes here.</summary>
[TestClass]
public class ProjectReferenceTests
{
    private static readonly string Root = FindRoot();

    private static readonly (string Name, string File, string[] References)[] Projects =
        Directory.EnumerateFiles( Root, "*.csproj", SearchOption.AllDirectories )
            .Select( file => (Path.GetFileNameWithoutExtension( file ), file, ReferencesOf( file )) )
            .ToArray();

    [TestMethod]
    public void Projects_reference_only_projects_in_this_solution()
    {
        Assert.IsNotEmpty( Projects );

        var outside =
            from project in Projects
            from reference in project.References
            where !reference.StartsWith( Root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase )
            select $"{project.Name} -> {reference}";

        Assert.AreEqual( "", string.Join( Environment.NewLine, outside ),
            "Share code between solutions with a NuGet package." );
    }

    [TestMethod]
    public void A_domain_does_not_reference_its_own_facets()
    {
        // Orders.Api and Orders.Persistence are facets of Orders. They depend on it, never the reverse.
        var reversed =
            from project in Projects
            from reference in project.References
            let target = Path.GetFileNameWithoutExtension( reference )
            where target.StartsWith( project.Name + ".", StringComparison.OrdinalIgnoreCase )
            select $"{project.Name} -> {target}";

        Assert.AreEqual( "", string.Join( Environment.NewLine, reversed ) );
    }

    private static string[] ReferencesOf( string file ) =>
        XDocument.Load( file )
            .Descendants( "ProjectReference" )
            .Select( x => x.Attribute( "Include" )!.Value.Replace( '\\', Path.DirectorySeparatorChar ) )
            .Select( path => Path.GetFullPath( path, Path.GetDirectoryName( file )! ) )
            .ToArray();

    private static string FindRoot()
    {
        for ( var folder = new DirectoryInfo( AppContext.BaseDirectory ); folder is not null; folder = folder.Parent )
        {
            if ( folder.EnumerateFiles( "*.slnx" ).Any() )
                return folder.FullName;
        }

        throw new InvalidOperationException( "The solution folder was not found." );
    }
}
