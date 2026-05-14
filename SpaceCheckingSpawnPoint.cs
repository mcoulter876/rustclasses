using System;
using UnityEngine;

// Token: 0x02000B58 RID: 2904
public class SpaceCheckingSpawnPoint : global::GenericSpawnPoint
{
	// Token: 0x0600575D RID: 22365 RVA: 0x001EF6C4 File Offset: 0x001ED8C4
	public override bool IsAvailableTo(GameObject prefab)
	{
		if (!base.IsAvailableTo(prefab))
		{
			return false;
		}
		if (this.customBoundsCheckScale == 0f)
		{
			return true;
		}
		if (this.useCustomBoundsCheckMask)
		{
			return global::SpawnHandler.CheckBounds(prefab, base.transform.position, base.transform.rotation, Vector3.one * this.customBoundsCheckScale, this.customBoundsCheckMask);
		}
		return SingletonComponent<global::SpawnHandler>.Instance.CheckBounds(prefab, base.transform.position, base.transform.rotation, Vector3.one * this.customBoundsCheckScale);
	}

	// Token: 0x04004572 RID: 17778
	public bool useCustomBoundsCheckMask;

	// Token: 0x04004573 RID: 17779
	public LayerMask customBoundsCheckMask;

	// Token: 0x04004574 RID: 17780
	public float customBoundsCheckScale = 1f;
}
