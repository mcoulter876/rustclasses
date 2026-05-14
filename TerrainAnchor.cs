using System;
using UnityEngine;

// Token: 0x02000DA3 RID: 3491
public class TerrainAnchor : global::PrefabAttribute
{
	// Token: 0x060060C5 RID: 24773 RVA: 0x002252E4 File Offset: 0x002234E4
	public void Apply(out float height, out float min, out float max, Vector3 pos, Vector3 scale, Quaternion rotation)
	{
		float num = 1f + this.SlopeScale * Mathf.InverseLerp(0f, 90f, Vector3.Angle(Vector3.up, rotation * Vector3.up));
		float num2 = this.Extents * scale.y * num;
		float num3 = this.Offset * scale.y * num;
		height = global::TerrainMeta.HeightMap.GetHeight(pos);
		min = height - num3 - num2;
		max = height - num3 + num2;
		if (this.Radius > 0f)
		{
			int num4 = global::TerrainMeta.HeightMap.Index(global::TerrainMeta.NormalizeX(pos.x - this.Radius));
			int num5 = global::TerrainMeta.HeightMap.Index(global::TerrainMeta.NormalizeX(pos.x + this.Radius));
			int num6 = global::TerrainMeta.HeightMap.Index(global::TerrainMeta.NormalizeZ(pos.z - this.Radius));
			int num7 = global::TerrainMeta.HeightMap.Index(global::TerrainMeta.NormalizeZ(pos.z + this.Radius));
			int num8 = num6;
			while (num8 <= num7 && max >= min)
			{
				int num9 = num4;
				while (num9 <= num5 && max >= min)
				{
					float height2 = global::TerrainMeta.HeightMap.GetHeight(num9, num8);
					min = Mathf.Max(min, height2 - num3 - num2);
					max = Mathf.Min(max, height2 - num3 + num2);
					num9++;
				}
				num8++;
			}
		}
	}

	// Token: 0x060060C6 RID: 24774 RVA: 0x00225448 File Offset: 0x00223648
	protected override Type GetIndexedType()
	{
		return typeof(global::TerrainAnchor);
	}

	// Token: 0x04005002 RID: 20482
	public float Extents = 1f;

	// Token: 0x04005003 RID: 20483
	public float Offset;

	// Token: 0x04005004 RID: 20484
	public float Radius;

	// Token: 0x04005005 RID: 20485
	public float SlopeScale;
}
