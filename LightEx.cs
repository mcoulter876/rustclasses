using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200065A RID: 1626
[DefaultExecutionOrder(-1)]
public class LightEx : global::UpdateBehaviour, IClientComponent
{
	// Token: 0x060040C3 RID: 16579 RVA: 0x00187880 File Offset: 0x00185A80
	protected void OnValidate()
	{
		global::LightEx.CheckConflict(base.gameObject);
	}

	// Token: 0x060040C4 RID: 16580 RVA: 0x00187890 File Offset: 0x00185A90
	public static bool CheckConflict(GameObject go)
	{
		return false;
	}

	// Token: 0x04002D97 RID: 11671
	public bool alterColor;

	// Token: 0x04002D98 RID: 11672
	public float colorTimeScale = 1f;

	// Token: 0x04002D99 RID: 11673
	public Color colorA = Color.red;

	// Token: 0x04002D9A RID: 11674
	public Color colorB = Color.yellow;

	// Token: 0x04002D9B RID: 11675
	public AnimationCurve blendCurve = new AnimationCurve();

	// Token: 0x04002D9C RID: 11676
	public bool loopColor = true;

	// Token: 0x04002D9D RID: 11677
	public bool alterIntensity;

	// Token: 0x04002D9E RID: 11678
	public float intensityTimeScale = 1f;

	// Token: 0x04002D9F RID: 11679
	public AnimationCurve intenseCurve = new AnimationCurve();

	// Token: 0x04002DA0 RID: 11680
	public float intensityCurveScale = 3f;

	// Token: 0x04002DA1 RID: 11681
	public bool loopIntensity = true;

	// Token: 0x04002DA2 RID: 11682
	public bool randomOffset;

	// Token: 0x04002DA3 RID: 11683
	public float randomIntensityStartScale = -1f;

	// Token: 0x04002DA4 RID: 11684
	public List<Light> syncLights = new List<Light>(0);
}
