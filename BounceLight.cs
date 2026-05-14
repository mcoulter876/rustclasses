using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200039D RID: 925
public class BounceLight : MonoBehaviour
{
	// Token: 0x04002084 RID: 8324
	public Light masterLight;

	// Token: 0x04002085 RID: 8325
	public float maxBounceLightDistance;

	// Token: 0x04002086 RID: 8326
	public float maxBounceLightSpawnRange;

	// Token: 0x04002087 RID: 8327
	public List<Light> bouncedLights = new List<Light>();

	// Token: 0x04002088 RID: 8328
	public GameObject bounceLightPrefab;

	// Token: 0x04002089 RID: 8329
	public int maxBounceLights = 64;

	// Token: 0x0400208A RID: 8330
	public float placementBias = 0.2f;

	// Token: 0x0400208B RID: 8331
	public float radiusFraction = 2f;

	// Token: 0x0400208C RID: 8332
	public float minPlacementDistance;

	// Token: 0x0400208D RID: 8333
	public float bounceIntensityOverrideScale = 1f;

	// Token: 0x0400208E RID: 8334
	public float mergeDist = 1f;
}
