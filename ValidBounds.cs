using System;
using UnityEngine;

// Token: 0x02000BA8 RID: 2984
public class ValidBounds : SingletonComponent<global::ValidBounds>
{
	// Token: 0x06005920 RID: 22816 RVA: 0x001F83E8 File Offset: 0x001F65E8
	public static bool Test(global::BaseEntity entity, Vector3 vPos)
	{
		if (!SingletonComponent<global::ValidBounds>.Instance)
		{
			return true;
		}
		if (entity != null && entity.net != null && entity.net.group != null && global::TutorialIsland.IsTutorialNetworkGroup(entity.net.group.ID))
		{
			return SingletonComponent<global::ValidBounds>.Instance.IsInsideOuterBounds(vPos);
		}
		return SingletonComponent<global::ValidBounds>.Instance.IsInsideInnerBounds(vPos);
	}

	// Token: 0x06005921 RID: 22817 RVA: 0x001F8450 File Offset: 0x001F6650
	public static float TestDist(global::BaseEntity entity, Vector3 vPos)
	{
		if (!SingletonComponent<global::ValidBounds>.Instance)
		{
			return float.MaxValue;
		}
		if (entity != null && entity.net != null && entity.net.group != null && global::TutorialIsland.IsTutorialNetworkGroup(entity.net.group.ID))
		{
			return float.MaxValue;
		}
		return SingletonComponent<global::ValidBounds>.Instance.DistToWorldEdge2D(vPos);
	}

	// Token: 0x06005922 RID: 22818 RVA: 0x001F84B8 File Offset: 0x001F66B8
	public static bool TestInnerBounds(Vector3 vPos)
	{
		return !SingletonComponent<global::ValidBounds>.Instance || SingletonComponent<global::ValidBounds>.Instance.IsInsideInnerBounds(vPos);
	}

	// Token: 0x06005923 RID: 22819 RVA: 0x001F84D4 File Offset: 0x001F66D4
	public static bool TestOuterBounds(Vector3 vPos)
	{
		return !SingletonComponent<global::ValidBounds>.Instance || SingletonComponent<global::ValidBounds>.Instance.IsInsideOuterBounds(vPos);
	}

	// Token: 0x06005924 RID: 22820 RVA: 0x001F84F0 File Offset: 0x001F66F0
	internal bool IsInsideInnerBounds(Vector3 vPos)
	{
		if (vPos.IsNaNOrInfinity())
		{
			return false;
		}
		if (global::DeepSeaManager.IsInsideDeepSea(vPos))
		{
			return true;
		}
		if (!this.worldBounds.Contains(vPos))
		{
			return false;
		}
		if (global::TerrainMeta.Terrain != null)
		{
			if (global::World.Procedural && vPos.y < global::TerrainMeta.Position.y)
			{
				return false;
			}
			if (global::TerrainMeta.OutOfMargin(vPos))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06005925 RID: 22821 RVA: 0x001F8554 File Offset: 0x001F6754
	internal bool IsInsideOuterBounds(Vector3 vPos)
	{
		if (vPos.IsNaNOrInfinity())
		{
			return false;
		}
		if (global::DeepSeaManager.IsInsideDeepSea(vPos))
		{
			return true;
		}
		Bounds bounds = new Bounds(this.worldBounds.center, new Vector3(this.worldBounds.size.x + global::TutorialIsland.TutorialBoundsSize * 2f, this.worldBounds.size.y, this.worldBounds.size.z + global::TutorialIsland.TutorialBoundsSize * 2f));
		if (!bounds.Contains(vPos))
		{
			return false;
		}
		if (global::TerrainMeta.Terrain != null)
		{
			if (global::World.Procedural && vPos.y < global::TerrainMeta.Position.y)
			{
				return false;
			}
			if (global::TerrainMeta.OutOfMarginPlusTutorialBounds(vPos))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06005926 RID: 22822 RVA: 0x001F8614 File Offset: 0x001F6814
	public static float GetMaximumPointTutorial()
	{
		if (SingletonComponent<global::ValidBounds>.Instance == null)
		{
			return 0f;
		}
		return Mathf.Min(global::TerrainMeta.Position.x + global::TerrainMeta.Size.x * 2f + global::TutorialIsland.TutorialBoundsSize, SingletonComponent<global::ValidBounds>.Instance.worldBounds.extents.x + global::TutorialIsland.TutorialBoundsSize);
	}

	// Token: 0x06005927 RID: 22823 RVA: 0x001F8674 File Offset: 0x001F6874
	public static float GetMaximumPoint()
	{
		if (SingletonComponent<global::ValidBounds>.Instance == null)
		{
			return 0f;
		}
		float num = SingletonComponent<global::ValidBounds>.Instance.worldBounds.max.x;
		if (global::TerrainMeta.Terrain != null)
		{
			num = Mathf.Min(global::TerrainMeta.Position.x + global::TerrainMeta.Size.x, num);
		}
		return num;
	}

	// Token: 0x06005928 RID: 22824 RVA: 0x001F86D4 File Offset: 0x001F68D4
	internal float DistToWorldEdge2D(Vector3 vPos)
	{
		if (!this.IsInsideInnerBounds(vPos))
		{
			return -1f;
		}
		float num = this.worldBounds.InnerDistToEdge2D(vPos);
		if (global::TerrainMeta.Terrain != null)
		{
			float b = global::TerrainMeta.InnerDistToEdge2D(vPos);
			return Mathf.Min(num, b);
		}
		return num;
	}

	// Token: 0x040046B4 RID: 18100
	public Bounds worldBounds;
}
