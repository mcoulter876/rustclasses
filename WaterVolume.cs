using System;
using Spatial;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;

// Token: 0x02000BAE RID: 2990
public class WaterVolume : global::TriggerBase
{
	// Token: 0x06005962 RID: 22882 RVA: 0x001FAAD4 File Offset: 0x001F8CD4
	protected unsafe override void Awake()
	{
		base.Awake();
		if (!global::WaterVolume.WaterVolumeBoundsGrid.Data.IsCreated)
		{
			*global::WaterVolume.WaterVolumeBoundsGrid.Data = new NativeGrid<OBB>(Allocator.Persistent, 32, 8096f, false);
		}
	}

	// Token: 0x06005963 RID: 22883 RVA: 0x001FAB0C File Offset: 0x001F8D0C
	private void OnEnable()
	{
		this.cachedTransform = base.transform;
		this.cachedBounds = new OBB(this.cachedTransform, this.WaterBounds);
		global::WaterVolume.WaterVolumeBoundsGrid.Data.AddUnique(this.cachedBounds, base.transform.position.x, base.transform.position.y);
	}

	// Token: 0x06005964 RID: 22884 RVA: 0x001FAB74 File Offset: 0x001F8D74
	protected override void OnDisable()
	{
		base.OnDisable();
		if (global::WaterVolume.WaterVolumeBoundsGrid.Data.IsCreated)
		{
			global::WaterVolume.WaterVolumeBoundsGrid.Data.Remove(this.cachedBounds);
		}
	}

	// Token: 0x06005965 RID: 22885 RVA: 0x001FABA4 File Offset: 0x001F8DA4
	private Plane GetWaterPlane()
	{
		return new Plane(this.cachedBounds.up, this.cachedBounds.position);
	}

	// Token: 0x06005966 RID: 22886 RVA: 0x001FABC4 File Offset: 0x001F8DC4
	public bool Test(Vector3 pos, out global::WaterLevel.WaterInfo info)
	{
		if (!this.waterEnabled)
		{
			info = default(global::WaterLevel.WaterInfo);
			return false;
		}
		this.UpdateCachedTransform();
		if (!this.cachedBounds.Contains(pos))
		{
			info = default(global::WaterLevel.WaterInfo);
			return false;
		}
		float b;
		if (!this.CheckCutOffPlanes(pos, out b))
		{
			info = default(global::WaterLevel.WaterInfo);
			return false;
		}
		Vector3 a = this.GetWaterPlane().ClosestPointOnPlane(pos);
		float y = (a + this.cachedBounds.up * this.cachedBounds.extents.y).y;
		float num = (a + -this.cachedBounds.up * this.cachedBounds.extents.y).y;
		num = Mathf.Max(num, b);
		info = default(global::WaterLevel.WaterInfo);
		info.isValid = true;
		info.artificalWater = !this.naturalSource;
		info.currentDepth = Mathf.Max(0f, y - pos.y);
		info.overallDepth = Mathf.Max(0f, y - num);
		info.surfaceLevel = y;
		return true;
	}

	// Token: 0x06005967 RID: 22887 RVA: 0x001FACDC File Offset: 0x001F8EDC
	public bool Test(Bounds bounds, out global::WaterLevel.WaterInfo info)
	{
		if (!this.waterEnabled)
		{
			info = default(global::WaterLevel.WaterInfo);
			return false;
		}
		this.UpdateCachedTransform();
		if (!this.cachedBounds.Contains(bounds.ClosestPoint(this.cachedBounds.position)))
		{
			info = default(global::WaterLevel.WaterInfo);
			return false;
		}
		float b;
		if (!this.CheckCutOffPlanes(bounds.center, out b))
		{
			info = default(global::WaterLevel.WaterInfo);
			return false;
		}
		Vector3 a = this.GetWaterPlane().ClosestPointOnPlane(bounds.center);
		float y = (a + this.cachedBounds.up * this.cachedBounds.extents.y).y;
		float num = (a + -this.cachedBounds.up * this.cachedBounds.extents.y).y;
		num = Mathf.Max(num, b);
		info = default(global::WaterLevel.WaterInfo);
		info.isValid = true;
		info.artificalWater = !this.naturalSource;
		info.currentDepth = Mathf.Max(0f, y - bounds.min.y);
		info.overallDepth = Mathf.Max(0f, y - num);
		info.surfaceLevel = y;
		return true;
	}

	// Token: 0x06005968 RID: 22888 RVA: 0x001FAE14 File Offset: 0x001F9014
	public bool Test(Vector3 start, Vector3 end, float radius, out global::WaterLevel.WaterInfo info)
	{
		if (!this.waterEnabled)
		{
			info = default(global::WaterLevel.WaterInfo);
			return false;
		}
		this.UpdateCachedTransform();
		Vector3 vector = (start + end) * 0.5f;
		float num = Mathf.Min(start.y, end.y) - radius;
		if (this.cachedBounds.Distance(start) >= radius && this.cachedBounds.Distance(end) >= radius)
		{
			info = default(global::WaterLevel.WaterInfo);
			return false;
		}
		float b;
		if (!this.CheckCutOffPlanes(vector, out b))
		{
			info = default(global::WaterLevel.WaterInfo);
			return false;
		}
		Vector3 a = this.GetWaterPlane().ClosestPointOnPlane(vector);
		float y = (a + this.cachedBounds.up * this.cachedBounds.extents.y).y;
		float num2 = (a + -this.cachedBounds.up * this.cachedBounds.extents.y).y;
		num2 = Mathf.Max(num2, b);
		info = default(global::WaterLevel.WaterInfo);
		info.isValid = true;
		info.artificalWater = !this.naturalSource;
		info.currentDepth = Mathf.Max(0f, y - num);
		info.overallDepth = Mathf.Max(0f, y - num2);
		info.surfaceLevel = y;
		return true;
	}

	// Token: 0x06005969 RID: 22889 RVA: 0x001FAF70 File Offset: 0x001F9170
	private bool CheckCutOffPlanes(Vector3 pos, out float bottomCutY)
	{
		int num = this.cutOffPlanes.Length;
		bottomCutY = float.MaxValue;
		bool result = true;
		for (int i = 0; i < num; i++)
		{
			if (this.cutOffPlanes[i] != null)
			{
				ref Vector3 ptr = this.cutOffPlanes[i].InverseTransformPoint(pos);
				Vector3 position = this.cutOffPlanes[i].position;
				if (Vector3.Dot(this.cutOffPlanes[i].up, this.cachedBounds.up) < -0.1f)
				{
					bottomCutY = Mathf.Min(bottomCutY, position.y);
				}
				if (ptr.y > 0f)
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	// Token: 0x0600596A RID: 22890 RVA: 0x001FB010 File Offset: 0x001F9210
	private void UpdateCachedTransform()
	{
		if (this.cachedTransform != null && this.cachedTransform.hasChanged)
		{
			this.cachedBounds = new OBB(this.cachedTransform, this.WaterBounds);
			if (global::WaterVolume.WaterVolumeBoundsGrid.Data.IsCreated)
			{
				global::WaterVolume.WaterVolumeBoundsGrid.Data.Remove(this.cachedBounds);
				global::WaterVolume.WaterVolumeBoundsGrid.Data.AddUnique(this.cachedBounds, base.transform.position.x, base.transform.position.y);
			}
			this.cachedTransform.hasChanged = false;
		}
	}

	// Token: 0x0600596B RID: 22891 RVA: 0x001FB0C0 File Offset: 0x001F92C0
	internal override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x040046D2 RID: 18130
	public Bounds WaterBounds = new Bounds(Vector3.zero, Vector3.one);

	// Token: 0x040046D3 RID: 18131
	private OBB cachedBounds;

	// Token: 0x040046D4 RID: 18132
	private Transform cachedTransform;

	// Token: 0x040046D5 RID: 18133
	public Transform[] cutOffPlanes = new Transform[0];

	// Token: 0x040046D6 RID: 18134
	[Tooltip("Allows filling bota bags, jugs, etc. Don't turn this on if the player is responsible for filling this water volume as that will allow water duplication")]
	public bool naturalSource;

	// Token: 0x040046D7 RID: 18135
	public bool waterEnabled = true;

	// Token: 0x040046D8 RID: 18136
	public static readonly SharedStatic<NativeGrid<OBB>> WaterVolumeBoundsGrid = SharedStatic<NativeGrid<OBB>>.GetOrCreateUnsafe(0U, 2557362639729487889L, 0L);
}
