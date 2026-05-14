using System;
using UnityEngine;

// Token: 0x02000EB8 RID: 3768
[CreateAssetMenu(fileName = "New Ocean Variant Material", menuName = "Water5/Ocean Variant Material")]
public class OceanVariantMaterial : ScriptableObject
{
	// Token: 0x0400544C RID: 21580
	public Color color;

	// Token: 0x0400544D RID: 21581
	public Color specColor;

	// Token: 0x0400544E RID: 21582
	public float smoothness;

	// Token: 0x0400544F RID: 21583
	public Color waterColor;

	// Token: 0x04005450 RID: 21584
	public Color waterExtinction;

	// Token: 0x04005451 RID: 21585
	public float scatteringCoefficient;

	// Token: 0x04005452 RID: 21586
	public Color subSurfaceColor;

	// Token: 0x04005453 RID: 21587
	public float subSurfaceAmount;

	// Token: 0x04005454 RID: 21588
	public float fadeInEnd;

	// Token: 0x04005455 RID: 21589
	public float fadeInBegin;
}
