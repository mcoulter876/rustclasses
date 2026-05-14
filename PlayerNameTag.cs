using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020008F2 RID: 2290
public class PlayerNameTag : MonoBehaviour
{
	// Token: 0x040039F3 RID: 14835
	public CanvasGroup canvasGroup;

	// Token: 0x040039F4 RID: 14836
	public Text text;

	// Token: 0x040039F5 RID: 14837
	public Gradient color;

	// Token: 0x040039F6 RID: 14838
	public float minDistance = 3f;

	// Token: 0x040039F7 RID: 14839
	public float maxDistance = 10f;

	// Token: 0x040039F8 RID: 14840
	public Vector3 positionOffset;

	// Token: 0x040039F9 RID: 14841
	public Transform parentBone;
}
