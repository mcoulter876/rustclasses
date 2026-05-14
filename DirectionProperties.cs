using System;
using UnityEngine;

// Token: 0x020005C4 RID: 1476
public class DirectionProperties : global::PrefabAttribute
{
	// Token: 0x06003F3B RID: 16187 RVA: 0x0017F510 File Offset: 0x0017D710
	protected override Type GetIndexedType()
	{
		return typeof(global::DirectionProperties);
	}

	// Token: 0x06003F3C RID: 16188 RVA: 0x0017F51C File Offset: 0x0017D71C
	public bool IsWeakspot(Transform tx, global::HitInfo info)
	{
		if (this.bounds.size == Vector3.zero)
		{
			return false;
		}
		global::BasePlayer initiatorPlayer = info.InitiatorPlayer;
		if (initiatorPlayer == null)
		{
			return false;
		}
		global::BaseEntity hitEntity = info.HitEntity;
		if (hitEntity == null)
		{
			return false;
		}
		Matrix4x4 worldToLocalMatrix = tx.worldToLocalMatrix;
		Vector3 b = worldToLocalMatrix.MultiplyPoint3x4(info.PointStart) - this.worldPosition;
		float num = this.worldForward.DotDegrees(b);
		Vector3 target = worldToLocalMatrix.MultiplyPoint3x4(info.HitPositionWorld);
		OBB obb = new OBB(this.worldPosition, this.worldRotation, this.bounds);
		Vector3 position = initiatorPlayer.eyes.position;
		global::WeakpointProperties[] array = global::PrefabAttribute.server.FindAll<global::WeakpointProperties>(hitEntity.prefabID);
		if (array != null && array.Length != 0)
		{
			bool flag = false;
			foreach (global::WeakpointProperties weakpointProperties in array)
			{
				if ((!weakpointProperties.BlockWhenRoofAttached || this.CheckWeakpointRoof(hitEntity)) && this.IsWeakspotVisible(hitEntity, position, tx.TransformPoint(weakpointProperties.worldPosition)))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		else if (!this.IsWeakspotVisible(hitEntity, position, tx.TransformPoint(obb.position)))
		{
			return false;
		}
		return num > 100f && obb.Contains(target);
	}

	// Token: 0x06003F3D RID: 16189 RVA: 0x0017F668 File Offset: 0x0017D868
	private bool CheckWeakpointRoof(global::BaseEntity hitEntity)
	{
		foreach (global::EntityLink entityLink in hitEntity.GetEntityLinks(true))
		{
			if (entityLink.socket is global::NeighbourSocket)
			{
				foreach (global::EntityLink entityLink2 in entityLink.connections)
				{
					global::BuildingBlock buildingBlock = entityLink2.owner as global::BuildingBlock;
					if (buildingBlock != null && (buildingBlock.ShortPrefabName == "roof" || buildingBlock.ShortPrefabName == "roof.triangle"))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	// Token: 0x06003F3E RID: 16190 RVA: 0x0017F73C File Offset: 0x0017D93C
	private bool IsWeakspotVisible(global::BaseEntity hitEntity, Vector3 playerEyes, Vector3 weakspotPos)
	{
		return hitEntity.IsVisible(playerEyes, weakspotPos, float.PositiveInfinity);
	}

	// Token: 0x04002B9A RID: 11162
	private const float radius = 200f;

	// Token: 0x04002B9B RID: 11163
	public Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);

	// Token: 0x04002B9C RID: 11164
	public global::ProtectionProperties extraProtection;
}
