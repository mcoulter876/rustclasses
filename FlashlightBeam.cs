using System;
using UnityEngine;

// Token: 0x0200048B RID: 1163
public class FlashlightBeam : MonoBehaviour, IClientComponent
{
	// Token: 0x0400255E RID: 9566
	public Vector2 scrollDir;

	// Token: 0x0400255F RID: 9567
	public Vector3 localEndPoint = new Vector3(0f, 0f, 2f);

	// Token: 0x04002560 RID: 9568
	public LineRenderer beamRenderer;
}
