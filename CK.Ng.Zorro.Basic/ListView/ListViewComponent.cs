using CK.Core;
using CK.TS.Angular;

namespace CK.Ng.Zorro;

[NgComponent( IsOptional = true )]
[Package<ZorroPackage>]
[Requires<TableComponent>]
public sealed class ListViewComponent : NgComponent
{
}
