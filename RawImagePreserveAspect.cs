using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011B4 RID: 4532
[RequireComponent(typeof(RawImage))]
[ExecuteAlways]
public class RawImagePreserveAspect : MonoBehaviour, IClientComponent
{
	// Token: 0x0400651F RID: 25887
	public RawImage rawImage;

	// Token: 0x04006520 RID: 25888
	public RectTransform rectTransform;

	// Token: 0x04006521 RID: 25889
	private Texture lastTexture;
}
