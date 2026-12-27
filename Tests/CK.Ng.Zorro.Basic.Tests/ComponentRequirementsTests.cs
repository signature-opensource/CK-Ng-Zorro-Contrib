using CK.Core;
using CK.Testing;
using CK.TS.Angular;
using CK.TypeScript;
using NUnit.Framework;
using Shouldly;
using System.IO;
using System.Threading.Tasks;
using static CK.Testing.MonitorTestHelper;

namespace CK.Ng.Zorro.Tests;

/// <summary>
/// The package of an application that uses the list view only.
/// </summary>
[NgPackage]
[Requires<ListViewComponent>]
public sealed class ListViewOnlyPackage : TypeScriptPackage
{
}

[TestFixture]
public class ComponentRequirementsTests
{
    // The list view imports the "SearchDebouncer" and the "TableAction" of the table (an optional component).
    [Test]
    public async Task the_list_view_brings_the_table_Async()
    {
        // An Angular application is generated inline.
        var targetProjectPath = TestHelper.GetTypeScriptInlineTargetProjectPath();
        var configuration = TestHelper.CreateDefaultEngineConfiguration();
        configuration.FirstBinPath.Path = TestHelper.BinFolder;
        configuration.FirstBinPath.EnsureTypeScriptConfigurationAspect( targetProjectPath );
        configuration.FirstBinPath.Types.Add( typeof( TypeScriptClientFeature ), typeof( ListViewOnlyPackage ) );
        configuration.FirstBinPath.Assemblies.Add( "CK.Ng.Zorro.Basic" );
        await configuration.RunSuccessfullyAsync();
        File.Exists( targetProjectPath.Combine( "ck-gen/CK/Ng/Zorro/list-view/list-view.ts" ) ).ShouldBeTrue();
        File.Exists( targetProjectPath.Combine( "ck-gen/CK/Ng/Zorro/table/search-debouncer.ts" ) ).ShouldBeTrue();
    }
}
