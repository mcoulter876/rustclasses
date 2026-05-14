using System;
using UnityEngine;

// Token: 0x02000455 RID: 1109
public class PathSpeedZone : MonoBehaviour, global::IAIPathSpeedZone
{
	// Token: 0x06003891 RID: 14481 RVA: 0x00162438 File Offset: 0x00160638
	public OBB WorldSpaceBounds()
	{
		return new OBB(base.transform.position, base.transform.lossyScale, base.transform.rotation, this.bounds);
	}

	// Token: 0x06003892 RID: 14482 RVA: 0x00162468 File Offset: 0x00160668
	public float GetMaxSpeed()
	{
		return this.maxVelocityPerSec;
	}

	// Token: 0x04002459 RID: 9305
	public Bounds bounds;

	// Token: 0x0400245A RID: 9306
	public OBB obbBounds;

	// Token: 0x0400245B RID: 9307
	public float maxVelocityPerSec = 5f;
}
