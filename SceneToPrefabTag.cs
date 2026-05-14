using System;
using UnityEngine;

// Token: 0x02000B39 RID: 2873
public class SceneToPrefabTag : MonoBehaviour, IEditorComponent
{
	// Token: 0x040044E3 RID: 17635
	public global::SceneToPrefabTag.TagType Type;

	// Token: 0x040044E4 RID: 17636
	public int SpecificLOD;

	// Token: 0x02000B3A RID: 2874
	public enum TagType
	{
		// Token: 0x040044E6 RID: 17638
		ForceInclude,
		// Token: 0x040044E7 RID: 17639
		ForceExclude,
		// Token: 0x040044E8 RID: 17640
		SingleMaterial,
		// Token: 0x040044E9 RID: 17641
		UseSpecificLOD,
		// Token: 0x040044EA RID: 17642
		ForceIncludeInHLODStillDisable
	}
}
