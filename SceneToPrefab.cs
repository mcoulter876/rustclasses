using System;
using UnityEngine;

// Token: 0x02000B38 RID: 2872
public class SceneToPrefab : MonoBehaviour, IEditorComponent
{
	// Token: 0x040044E0 RID: 17632
	public bool flattenHierarchy;

	// Token: 0x040044E1 RID: 17633
	public GameObject outputPrefab;

	// Token: 0x040044E2 RID: 17634
	[Tooltip("If true the HLOD generation will be skipped and the previous results will be used, good to use if non-visual changes were made (eg.triggers)")]
	public bool skipAllHlod;
}
