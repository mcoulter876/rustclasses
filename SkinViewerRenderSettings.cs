using System;
using UnityEngine;

// Token: 0x0200002E RID: 46
public class SkinViewerRenderSettings : MonoBehaviour
{
	// Token: 0x04000081 RID: 129
	[global::ItemSelector]
	public global::ItemDefinition ItemDefinition;

	// Token: 0x04000082 RID: 130
	public int itemID;

	// Token: 0x04000083 RID: 131
	public Transform CustomLightingRig;

	// Token: 0x04000084 RID: 132
	[Space]
	public bool overrideFullScreenPosition;

	// Token: 0x04000085 RID: 133
	public Vector3 fullScreenPositionOffset;

	// Token: 0x04000086 RID: 134
	[Space]
	public bool overrideFullScreenRotation;

	// Token: 0x04000087 RID: 135
	public Vector3 fullScreenRotation;

	// Token: 0x04000088 RID: 136
	[Space]
	public bool overrideZoom;

	// Token: 0x04000089 RID: 137
	public Vector2 minMaxZoom = new Vector2(20f, 8f);
}
