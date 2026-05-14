using System;
using UnityEngine;

// Token: 0x02000EBA RID: 3770
[ExecuteInEditMode]
public class WaterBody : MonoBehaviour
{
	// Token: 0x170007C4 RID: 1988
	// (get) Token: 0x06006502 RID: 25858 RVA: 0x00247834 File Offset: 0x00245A34
	// (set) Token: 0x06006501 RID: 25857 RVA: 0x00247828 File Offset: 0x00245A28
	public Transform Transform { get; private set; }

	// Token: 0x06006503 RID: 25859 RVA: 0x0024783C File Offset: 0x00245A3C
	private void Awake()
	{
		this.Transform = base.transform;
	}

	// Token: 0x06006504 RID: 25860 RVA: 0x0024784C File Offset: 0x00245A4C
	private void OnEnable()
	{
		global::WaterSystem.RegisterBody(this);
	}

	// Token: 0x06006505 RID: 25861 RVA: 0x00247854 File Offset: 0x00245A54
	private void OnDisable()
	{
		global::WaterSystem.UnregisterBody(this);
	}

	// Token: 0x06006506 RID: 25862 RVA: 0x0024785C File Offset: 0x00245A5C
	public void OnOceanLevelChanged(float newLevel)
	{
		if (!this.IsOcean || this.Triggers == null || this.Triggers.Length == 0)
		{
			return;
		}
		foreach (Collider collider in this.Triggers)
		{
			if (!(collider == null))
			{
				Vector3 position = collider.transform.position;
				position.y = newLevel;
				collider.transform.position = position;
			}
		}
	}

	// Token: 0x06006507 RID: 25863 RVA: 0x002478C8 File Offset: 0x00245AC8
	public float MinWaterLevel()
	{
		float num = base.transform.position.y;
		if (this.Triggers == null || this.Triggers.Length == 0)
		{
			return num;
		}
		foreach (Collider collider in this.Triggers)
		{
			if (!(collider == null))
			{
				num = Mathf.Min(num, collider.bounds.max.y);
			}
		}
		return num;
	}

	// Token: 0x06006508 RID: 25864 RVA: 0x00247938 File Offset: 0x00245B38
	public float SqrDistance(Vector3 point)
	{
		float num = float.MaxValue;
		if (this.Triggers == null || this.Triggers.Length == 0)
		{
			return num;
		}
		foreach (Collider collider in this.Triggers)
		{
			if (!(collider == null))
			{
				MeshCollider meshCollider = collider as MeshCollider;
				if (meshCollider == null || meshCollider.convex)
				{
					num = Mathf.Min(num, (collider.ClosestPoint(point) - point).sqrMagnitude);
				}
				else
				{
					num = Mathf.Min(num, (collider.ClosestPointOnBounds(point) - point).sqrMagnitude);
				}
			}
		}
		return num;
	}

	// Token: 0x06006509 RID: 25865 RVA: 0x002479D8 File Offset: 0x00245BD8
	public int GetTopologyMask()
	{
		global::WaterBodyType type = this.Type;
		switch (type)
		{
		case global::WaterBodyType.Ocean:
			return 128;
		case global::WaterBodyType.River:
			return 16384;
		case (global::WaterBodyType)3:
			break;
		case global::WaterBodyType.Lake:
			return 65536;
		default:
			if (type == global::WaterBodyType.Pool)
			{
				return 65536;
			}
			if (type == global::WaterBodyType.Moonpool)
			{
				return 128;
			}
			break;
		}
		return 65536;
	}

	// Token: 0x0400545D RID: 21597
	public global::WaterBodyType Type = global::WaterBodyType.Lake;

	// Token: 0x0400545E RID: 21598
	public Renderer Renderer;

	// Token: 0x0400545F RID: 21599
	public Collider[] Triggers;

	// Token: 0x04005460 RID: 21600
	public bool IsOcean;

	// Token: 0x04005462 RID: 21602
	public global::WaterBody.FishingTag FishingType;

	// Token: 0x02000EBB RID: 3771
	[Flags]
	public enum FishingTag
	{
		// Token: 0x04005464 RID: 21604
		MoonPool = 1,
		// Token: 0x04005465 RID: 21605
		River = 2,
		// Token: 0x04005466 RID: 21606
		Ocean = 4,
		// Token: 0x04005467 RID: 21607
		Swamp = 8
	}
}
