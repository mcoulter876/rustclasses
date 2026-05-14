using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020005F1 RID: 1521
public class SocketMod_RoadCheck : global::SocketMod
{
	// Token: 0x170004A1 RID: 1185
	// (get) Token: 0x06003FCF RID: 16335 RVA: 0x00181E7C File Offset: 0x0018007C
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			if (!this.wantsCollide)
			{
				return global::ConstructionErrors.CantPlaceOnRoad;
			}
			return global::ConstructionErrors.MustPlaceOnRoad;
		}
	}

	// Token: 0x06003FD0 RID: 16336 RVA: 0x00181E94 File Offset: 0x00180094
	public override bool DoCheck(global::Construction.Placement place)
	{
		Vector3 position = place.position + place.rotation * this.worldPosition;
		List<Collider> list = Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapSphere(position, this.sphereRadius, list, this.layerMask.value, QueryTriggerInteraction.Collide);
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			Collider collider = list[i];
			if (collider != null && collider.gameObject.HasCustomTag(global::GameObjectTag.Road))
			{
				flag = true;
				break;
			}
		}
		bool result = this.wantsCollide == flag;
		Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x04002C36 RID: 11318
	public float sphereRadius = 1f;

	// Token: 0x04002C37 RID: 11319
	public bool wantsCollide;

	// Token: 0x04002C38 RID: 11320
	public LayerMask layerMask = 65536;
}
