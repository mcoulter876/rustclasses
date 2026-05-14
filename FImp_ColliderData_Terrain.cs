using System;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x0200166C RID: 5740
	public class FImp_ColliderData_Terrain : FImp_ColliderData_Base
	{
		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06008120 RID: 33056 RVA: 0x002D99B4 File Offset: 0x002D7BB4
		// (set) Token: 0x06008121 RID: 33057 RVA: 0x002D99BC File Offset: 0x002D7BBC
		public TerrainCollider TerrCollider { get; private set; }

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06008122 RID: 33058 RVA: 0x002D99C8 File Offset: 0x002D7BC8
		// (set) Token: 0x06008123 RID: 33059 RVA: 0x002D99D0 File Offset: 0x002D7BD0
		public Terrain TerrainComponent { get; private set; }

		// Token: 0x06008124 RID: 33060 RVA: 0x002D99DC File Offset: 0x002D7BDC
		public FImp_ColliderData_Terrain(TerrainCollider collider)
		{
			base.Collider = collider;
			base.Transform = collider.transform;
			this.TerrCollider = collider;
			base.ColliderType = FImp_ColliderData_Base.EFColliderType.Terrain;
			this.TerrainComponent = collider.GetComponent<Terrain>();
		}

		// Token: 0x06008125 RID: 33061 RVA: 0x002D9A14 File Offset: 0x002D7C14
		public override bool PushIfInside(ref Vector3 segmentPosition, float segmentRadius, Vector3 segmentOffset)
		{
			if (segmentPosition.x + segmentRadius < this.TerrainComponent.GetPosition().x - segmentRadius || segmentPosition.x > this.TerrainComponent.GetPosition().x + this.TerrainComponent.terrainData.size.x || segmentPosition.z + segmentRadius < this.TerrainComponent.GetPosition().z - segmentRadius || segmentPosition.z > this.TerrainComponent.GetPosition().z + this.TerrainComponent.terrainData.size.z)
			{
				return false;
			}
			Vector3 vector = segmentPosition + segmentOffset;
			Vector3 vector2 = vector;
			vector2.y = this.TerrCollider.transform.position.y + this.TerrainComponent.SampleHeight(vector);
			float magnitude = (vector - vector2).magnitude;
			float num = 1f;
			if (vector.y < vector2.y)
			{
				num = 4f;
			}
			else if (vector.y + segmentRadius * 2f < vector2.y)
			{
				num = 8f;
			}
			if (magnitude < segmentRadius * num)
			{
				Vector3 a = vector2 - vector;
				Vector3 b;
				if (num > 1f)
				{
					b = a + a.normalized * segmentRadius;
				}
				else
				{
					b = a - a.normalized * segmentRadius;
				}
				segmentPosition += b;
				return true;
			}
			return false;
		}

		// Token: 0x06008126 RID: 33062 RVA: 0x002D9B90 File Offset: 0x002D7D90
		public static void PushOutFromTerrain(TerrainCollider terrainCollider, float segmentRadius, ref Vector3 point)
		{
			Terrain component = terrainCollider.GetComponent<Terrain>();
			Vector3 origin = point;
			origin.y = terrainCollider.transform.position.y + component.SampleHeight(point) + segmentRadius;
			Ray ray = new Ray(origin, Vector3.down);
			RaycastHit raycastHit;
			if (terrainCollider.Raycast(ray, out raycastHit, segmentRadius * 2f))
			{
				float magnitude = (point - raycastHit.point).magnitude;
				float num = 1f;
				if (raycastHit.point.y > point.y + segmentRadius * 0.9f)
				{
					num = 8f;
				}
				else if (raycastHit.point.y > point.y)
				{
					num = 4f;
				}
				if (magnitude < segmentRadius * num)
				{
					Vector3 a = raycastHit.point - point;
					Vector3 b;
					if (num > 1f)
					{
						b = a + a.normalized * segmentRadius;
					}
					else
					{
						b = a - a.normalized * segmentRadius;
					}
					point += b;
				}
			}
		}
	}
}
