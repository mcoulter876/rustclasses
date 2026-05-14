using System;
using UnityEngine;

// Token: 0x0200090E RID: 2318
public class TreeMarkerData : global::PrefabAttribute, IServerComponent
{
	// Token: 0x06004D20 RID: 19744 RVA: 0x001BFA58 File Offset: 0x001BDC58
	protected override Type GetIndexedType()
	{
		return typeof(global::TreeMarkerData);
	}

	// Token: 0x06004D21 RID: 19745 RVA: 0x001BFA64 File Offset: 0x001BDC64
	public Vector3 GetNearbyPoint(Vector3 point, ref int ignoreIndex, out Vector3 normal)
	{
		int num = this.Markers.Length;
		if (ignoreIndex != -1 && this.ProcessAngleChecks)
		{
			ignoreIndex++;
			if (ignoreIndex >= num)
			{
				ignoreIndex = 0;
			}
			normal = this.Markers[ignoreIndex].LocalNormal;
			return this.Markers[ignoreIndex].LocalPosition;
		}
		int num2 = UnityEngine.Random.Range(0, num);
		float num3 = float.MaxValue;
		int num4 = -1;
		for (int i = 0; i < num; i++)
		{
			if (ignoreIndex != num2)
			{
				global::TreeMarkerData.MarkerLocation markerLocation = this.Markers[num2];
				if (markerLocation.LocalPosition.y >= this.MinY)
				{
					Vector3 localPosition = markerLocation.LocalPosition;
					localPosition.y = Mathf.Lerp(localPosition.y, point.y, 0.5f);
					float num5 = (localPosition - point).sqrMagnitude;
					num5 *= UnityEngine.Random.Range(0.95f, 1.05f);
					if (num5 < num3)
					{
						num3 = num5;
						num4 = num2;
					}
					num2++;
					if (num2 >= num)
					{
						num2 = 0;
					}
				}
			}
		}
		if (num4 > -1)
		{
			normal = this.Markers[num4].LocalNormal;
			ignoreIndex = num4;
			return this.Markers[num4].LocalPosition;
		}
		normal = this.Markers[0].LocalNormal;
		return this.Markers[0].LocalPosition;
	}

	// Token: 0x04003A56 RID: 14934
	public global::TreeMarkerData.GenerationArc[] GenerationArcs;

	// Token: 0x04003A57 RID: 14935
	public global::TreeMarkerData.MarkerLocation[] Markers;

	// Token: 0x04003A58 RID: 14936
	public Vector3 GenerationStartPoint = Vector3.up * 2f;

	// Token: 0x04003A59 RID: 14937
	public float GenerationRadius = 2f;

	// Token: 0x04003A5A RID: 14938
	public float MaxY = 1.7f;

	// Token: 0x04003A5B RID: 14939
	public float MinY = 0.2f;

	// Token: 0x04003A5C RID: 14940
	public bool ProcessAngleChecks;

	// Token: 0x0200090F RID: 2319
	[Serializable]
	public struct MarkerLocation
	{
		// Token: 0x04003A5D RID: 14941
		public Vector3 LocalPosition;

		// Token: 0x04003A5E RID: 14942
		public Vector3 LocalNormal;
	}

	// Token: 0x02000910 RID: 2320
	[Serializable]
	public struct GenerationArc
	{
		// Token: 0x04003A5F RID: 14943
		public Vector3 CentrePoint;

		// Token: 0x04003A60 RID: 14944
		public float Radius;

		// Token: 0x04003A61 RID: 14945
		public Vector3 Rotation;

		// Token: 0x04003A62 RID: 14946
		public int OverrideCount;
	}
}
