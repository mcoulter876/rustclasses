using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020005F2 RID: 1522
public class SocketMod_SphereCheck : global::SocketMod
{
	// Token: 0x170004A2 RID: 1186
	// (get) Token: 0x06003FD2 RID: 16338 RVA: 0x00181F4C File Offset: 0x0018014C
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			return this.lastError;
		}
	}

	// Token: 0x06003FD3 RID: 16339 RVA: 0x00181F54 File Offset: 0x00180154
	public override bool DoCheck(global::Construction.Placement place)
	{
		Vector3 position = place.position + place.rotation * this.worldPosition;
		List<Collider> list = Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapSphere(position, this.sphereRadius, list, this.layerMask.value, QueryTriggerInteraction.Collide);
		if (this.requireMonument)
		{
			for (int i = 0; i < list.Count; i++)
			{
				Collider collider = list[i];
				if (!collider.gameObject.HasCustomTag(global::GameObjectTag.BlockBarricadePlacement) && (collider.GetMonument(true) == null || collider.gameObject.HasCustomTag(global::GameObjectTag.AllowBarricadePlacement)))
				{
					list.RemoveAt(i);
					i--;
				}
			}
		}
		bool flag = this.wantsCollide == list.Count > 0;
		if (this.entityWhitelist.Length != 0)
		{
			foreach (Collider collider2 in list)
			{
				global::BaseEntity baseEntity = collider2.ToBaseEntity(false);
				if (baseEntity != null)
				{
					flag = global::DeployVolume.CheckEntityList(baseEntity, this.entityWhitelist, true);
				}
			}
		}
		if (!flag)
		{
			this.lastError = global::ConstructionErrors.NotStableEnough;
			if (this.layerMask == 2097152 || this.layerMask == 136314880)
			{
				this.lastError = (this.wantsCollide ? global::ConstructionErrors.MustPlaceOnConstruction : global::ConstructionErrors.CantPlaceOnConstruction);
				goto IL_223;
			}
			if (!this.wantsCollide && this.requireMonument)
			{
				this.lastError = global::ConstructionErrors.CantPlaceOnMonument;
				goto IL_223;
			}
			if (this.wantsCollide || list.Count <= 0)
			{
				goto IL_223;
			}
			using (List<Collider>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Collider lastDeployHit = enumerator.Current;
					string blockedByErrorFromCollider = global::ConstructionErrors.GetBlockedByErrorFromCollider(global::DeployVolume.LastDeployHit = lastDeployHit, null);
					if (!string.IsNullOrEmpty(blockedByErrorFromCollider))
					{
						global::Construction.lastPlacementErrorIsDetailed = true;
						this.lastError = blockedByErrorFromCollider;
						break;
					}
				}
				goto IL_223;
			}
		}
		if (!this.ignoreAntiLargeVehicleCheck && this.wantsCollide && (this.layerMask & 134217728) == 0)
		{
			flag = !global::GamePhysics.CheckSphere(place.position, 5f, 134217728, QueryTriggerInteraction.UseGlobal);
			if (!flag)
			{
				this.lastError = global::ConstructionErrors.InvalidAreaVehicleLarge;
			}
		}
		IL_223:
		Pool.FreeUnmanaged<Collider>(ref list);
		return flag;
	}

	// Token: 0x04002C39 RID: 11321
	public float sphereRadius = 1f;

	// Token: 0x04002C3A RID: 11322
	public LayerMask layerMask;

	// Token: 0x04002C3B RID: 11323
	public bool wantsCollide;

	// Token: 0x04002C3C RID: 11324
	public bool requireMonument;

	// Token: 0x04002C3D RID: 11325
	public bool ignoreAntiLargeVehicleCheck;

	// Token: 0x04002C3E RID: 11326
	[Space]
	public global::BaseEntity[] entityWhitelist;

	// Token: 0x04002C3F RID: 11327
	private Translate.Phrase lastError = new Translate.Phrase("", "");
}
