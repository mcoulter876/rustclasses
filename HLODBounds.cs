using System;
using UnityEngine;

// Token: 0x02000AE8 RID: 2792
public class HLODBounds : MonoBehaviour, IEditorComponent
{
	// Token: 0x040043CE RID: 17358
	[Tooltip("The bounds that this HLOD will cover. This should not overlap with any other HLODs")]
	public Bounds MeshBounds = new Bounds(Vector3.zero, new Vector3(50f, 25f, 50f));

	// Token: 0x040043CF RID: 17359
	[Tooltip("Assets created will use this prefix. Make sure multiple HLODS in a scene have different prefixes")]
	public string MeshPrefix = "root";

	// Token: 0x040043D0 RID: 17360
	[Tooltip("The point from which to calculate the HLOD. Any RendererLODs that are visible at this distance will baked into the HLOD mesh")]
	public float CullDistance = 100f;

	// Token: 0x040043D1 RID: 17361
	[Tooltip("If set, the lod will take over at this distance instead of the CullDistance (eg. we make a model based on what this area looks like at 200m but we actually want it take over rendering at 300m)")]
	public float OverrideLodDistance;

	// Token: 0x040043D2 RID: 17362
	[Tooltip("Any renderers below this height will considered culled even if they are visible from a distance. Good for underground areas")]
	public float CullBelowHeight;

	// Token: 0x040043D3 RID: 17363
	[Tooltip("Optimises the mesh produced by removing non-visible and small faces. Can turn it off during dev but should be on for final builds")]
	public bool ApplyMeshTrimming = true;

	// Token: 0x040043D4 RID: 17364
	public MeshTrimSettings Settings = MeshTrimSettings.Default;

	// Token: 0x040043D5 RID: 17365
	public global::LODComponent DebugComponent;

	// Token: 0x040043D6 RID: 17366
	public bool ShowTrimSettings;

	// Token: 0x040043D7 RID: 17367
	[Tooltip("Prints out information about what the baker is doing, helpful for diagnosing errors")]
	public bool DebugMode;
}
