using System;
using UnityEngine;

// Token: 0x020005E3 RID: 1507
public class SocketMod_AreaCheck : global::SocketMod
{
	// Token: 0x17000499 RID: 1177
	// (get) Token: 0x06003F9B RID: 16283 RVA: 0x00180BDC File Offset: 0x0017EDDC
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			return this.lastError;
		}
	}

	// Token: 0x06003F9C RID: 16284 RVA: 0x00180BE4 File Offset: 0x0017EDE4
	public static bool IsInArea(Vector3 position, Quaternion rotation, Bounds bounds, LayerMask layerMask, global::BaseEntity entity = null)
	{
		return global::GamePhysics.CheckOBBAndEntity(new OBB(position, rotation, bounds), layerMask.value, QueryTriggerInteraction.UseGlobal, entity);
	}

	// Token: 0x06003F9D RID: 16285 RVA: 0x00180C00 File Offset: 0x0017EE00
	public bool DoCheck(Vector3 position, Quaternion rotation, global::BaseEntity entity = null)
	{
		Vector3 position2 = position + rotation * this.worldPosition;
		Quaternion rotation2 = rotation * this.worldRotation;
		return global::SocketMod_AreaCheck.IsInArea(position2, rotation2, this.bounds, this.layerMask, entity) == this.wantsInside;
	}

	// Token: 0x06003F9E RID: 16286 RVA: 0x00180C48 File Offset: 0x0017EE48
	public override bool DoCheck(global::Construction.Placement place)
	{
		bool flag = this.DoCheck(place.position, place.rotation, null);
		if (!flag)
		{
			this.lastError = global::ConstructionErrors.NotStableEnough;
			if (this.layerMask == 2097152 || this.layerMask == 136314880)
			{
				this.lastError = (this.wantsInside ? global::ConstructionErrors.MustPlaceOnConstruction : global::ConstructionErrors.CantPlaceOnConstruction);
			}
		}
		else if (!this.ignoreAntiLargeVehicleCheck && this.wantsInside && (this.layerMask & 134217728) == 0)
		{
			flag = !global::GamePhysics.CheckSphere(place.position, 5f, 134217728, QueryTriggerInteraction.UseGlobal);
			if (!flag)
			{
				this.lastError = global::ConstructionErrors.InvalidAreaVehicleLarge;
			}
		}
		return flag;
	}

	// Token: 0x04002C07 RID: 11271
	public Bounds bounds = new Bounds(Vector3.zero, Vector3.one * 0.1f);

	// Token: 0x04002C08 RID: 11272
	public LayerMask layerMask;

	// Token: 0x04002C09 RID: 11273
	public bool wantsInside = true;

	// Token: 0x04002C0A RID: 11274
	public bool ignoreAntiLargeVehicleCheck;

	// Token: 0x04002C0B RID: 11275
	private Translate.Phrase lastError = new Translate.Phrase("", "");
}
