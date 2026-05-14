using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000481 RID: 1153
public class ClientIOLine : global::BaseMonoBehaviour, global::INotifyLOD
{
	// Token: 0x0400252A RID: 9514
	public LineRenderer _line;

	// Token: 0x0400252B RID: 9515
	public global::NotifyLOD lod;

	// Token: 0x0400252C RID: 9516
	public Material directionalMaterial;

	// Token: 0x0400252D RID: 9517
	public Material defaultMaterial;

	// Token: 0x0400252E RID: 9518
	public global::IOEntity.IOType lineType;

	// Token: 0x0400252F RID: 9519
	public global::WireTool.WireColour colour;

	// Token: 0x04002530 RID: 9520
	public static List<global::ClientIOLine> allLines = new List<global::ClientIOLine>();

	// Token: 0x04002531 RID: 9521
	public global::IOEntity ownerIOEnt;

	// Token: 0x04002532 RID: 9522
	public float[] slackLevels = new float[18];

	// Token: 0x04002533 RID: 9523
	public Vector3[] originalPositions = new Vector3[18];
}
