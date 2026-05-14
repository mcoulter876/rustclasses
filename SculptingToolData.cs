using System;
using UnityEngine;

// Token: 0x0200091E RID: 2334
public class SculptingToolData : global::PrefabAttribute
{
	// Token: 0x06004D4C RID: 19788 RVA: 0x001C1540 File Offset: 0x001BF740
	protected override Type GetIndexedType()
	{
		return typeof(global::SculptingToolData);
	}

	// Token: 0x170005DB RID: 1499
	// (get) Token: 0x06004D4D RID: 19789 RVA: 0x001C154C File Offset: 0x001BF74C
	public bool AllowCarve
	{
		get
		{
			return (this.CarvingModes & global::SculptingToolData.CarvingMode.Carve) > (global::SculptingToolData.CarvingMode)0;
		}
	}

	// Token: 0x170005DC RID: 1500
	// (get) Token: 0x06004D4E RID: 19790 RVA: 0x001C155C File Offset: 0x001BF75C
	public bool AllowSmooth
	{
		get
		{
			return (this.CarvingModes & global::SculptingToolData.CarvingMode.Smooth) > (global::SculptingToolData.CarvingMode)0;
		}
	}

	// Token: 0x170005DD RID: 1501
	// (get) Token: 0x06004D4F RID: 19791 RVA: 0x001C156C File Offset: 0x001BF76C
	public bool AllowAdditive
	{
		get
		{
			return (this.CarvingModes & global::SculptingToolData.CarvingMode.Additive) > (global::SculptingToolData.CarvingMode)0;
		}
	}

	// Token: 0x170005DE RID: 1502
	// (get) Token: 0x06004D50 RID: 19792 RVA: 0x001C157C File Offset: 0x001BF77C
	public int MinCarvingSize
	{
		get
		{
			return this.CarvingSizeLimits.x;
		}
	}

	// Token: 0x170005DF RID: 1503
	// (get) Token: 0x06004D51 RID: 19793 RVA: 0x001C158C File Offset: 0x001BF78C
	public int MaxCarvingSize
	{
		get
		{
			return this.CarvingSizeLimits.y;
		}
	}

	// Token: 0x04003A8F RID: 14991
	public global::SculptingToolData.CarvingShapeType CarvingShape;

	// Token: 0x04003A90 RID: 14992
	public global::SculptingToolData.CarvingMode CarvingModes = global::SculptingToolData.CarvingMode.Carve | global::SculptingToolData.CarvingMode.Smooth | global::SculptingToolData.CarvingMode.Additive;

	// Token: 0x04003A91 RID: 14993
	public Vector2Int CarvingSizeLimits = new Vector2Int(2, 5);

	// Token: 0x0200091F RID: 2335
	public enum CarvingShapeType
	{
		// Token: 0x04003A93 RID: 14995
		Cylinder,
		// Token: 0x04003A94 RID: 14996
		Sphere,
		// Token: 0x04003A95 RID: 14997
		Rectangle
	}

	// Token: 0x02000920 RID: 2336
	[Flags]
	public enum CarvingMode
	{
		// Token: 0x04003A97 RID: 14999
		Carve = 1,
		// Token: 0x04003A98 RID: 15000
		Smooth = 2,
		// Token: 0x04003A99 RID: 15001
		Additive = 4
	}
}
