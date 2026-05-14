using System;
using UnityEngine;

// Token: 0x020005E1 RID: 1505
public class SocketMod_Anchor : global::SocketMod
{
	// Token: 0x06003F95 RID: 16277 RVA: 0x00180AB8 File Offset: 0x0017ECB8
	public override bool DoCheck(global::Construction.Placement place)
	{
		Vector3 pos = place.position + place.rotation * this.worldPosition;
		return this.CanSeeNetting(pos);
	}

	// Token: 0x06003F96 RID: 16278 RVA: 0x00180AEC File Offset: 0x0017ECEC
	private bool CanSeeNetting(Vector3 pos)
	{
		pos += Vector3.up;
		RaycastHit raycastHit;
		return global::GamePhysics.Trace(new Ray(pos, Vector3.down), this.Radius, out raycastHit, 10f, 144769024, QueryTriggerInteraction.UseGlobal, null) && raycastHit.collider.GetComponent<global::BoatBuildingNetting>() != null;
	}

	// Token: 0x04002C02 RID: 11266
	public float Radius = 0.38f;
}
