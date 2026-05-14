using System;

namespace TinyJSON
{
	// Token: 0x020013B2 RID: 5042
	[Flags]
	public enum EncodeOptions
	{
		// Token: 0x04006DB0 RID: 28080
		None = 0,
		// Token: 0x04006DB1 RID: 28081
		PrettyPrint = 1,
		// Token: 0x04006DB2 RID: 28082
		NoTypeHints = 2,
		// Token: 0x04006DB3 RID: 28083
		IncludePublicProperties = 4,
		// Token: 0x04006DB4 RID: 28084
		EnforceHierarchyOrder = 8,
		// Token: 0x04006DB5 RID: 28085
		[Obsolete("Use EncodeOptions.EnforceHierarchyOrder instead.")]
		EnforceHeirarchyOrder = 8
	}
}
