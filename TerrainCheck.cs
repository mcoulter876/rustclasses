using System;
using UnityEngine;

// Token: 0x02000DA7 RID: 3495
public class TerrainCheck : global::PrefabAttribute
{
	// Token: 0x060060CC RID: 24780 RVA: 0x00225608 File Offset: 0x00223808
	public bool Check(Vector3 pos)
	{
		float extents = this.Extents;
		float height = global::TerrainMeta.HeightMap.GetHeight(pos);
		float num = pos.y - extents;
		float num2 = pos.y + extents;
		return num <= height && num2 >= height;
	}

	// Token: 0x060060CD RID: 24781 RVA: 0x00225648 File Offset: 0x00223848
	protected override Type GetIndexedType()
	{
		return typeof(global::TerrainCheck);
	}

	// Token: 0x04005012 RID: 20498
	public bool Rotate = true;

	// Token: 0x04005013 RID: 20499
	public float Extents = 1f;
}
