using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020005E5 RID: 1509
public class SocketMod_BoatBuildingNettingPoint : global::SocketMod
{
	// Token: 0x1700049A RID: 1178
	// (get) Token: 0x06003FA5 RID: 16293 RVA: 0x00181208 File Offset: 0x0017F408
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			return global::SocketMod_BoatBuildingNettingPoint.lastError;
		}
	}

	// Token: 0x06003FA6 RID: 16294 RVA: 0x00181210 File Offset: 0x0017F410
	public static bool IsOnBoatBuildingNetting(Vector3 vPoint)
	{
		List<RaycastHit> list = Pool.Get<List<RaycastHit>>();
		global::GamePhysics.TraceAllUnordered(new Ray(vPoint + Vector3.up * 3f, Vector3.down), 0f, list, 3f, 8388608, QueryTriggerInteraction.UseGlobal, null);
		foreach (RaycastHit raycastHit in list)
		{
			if (raycastHit.collider.gameObject.CompareTag("BoatBuildingNetting"))
			{
				Pool.FreeUnmanaged<RaycastHit>(ref list);
				return true;
			}
		}
		Pool.FreeUnmanaged<RaycastHit>(ref list);
		return false;
	}

	// Token: 0x06003FA7 RID: 16295 RVA: 0x001812C0 File Offset: 0x0017F4C0
	public override bool DoCheck(global::Construction.Placement place)
	{
		Vector3 vPoint = place.position + place.rotation * this.worldPosition;
		global::SocketMod_BoatBuildingNettingPoint.lastError = null;
		if (global::SocketMod_BoatBuildingNettingPoint.IsOnBoatBuildingNetting(vPoint))
		{
			return true;
		}
		if (global::SocketMod_BoatBuildingNettingPoint.lastError == null)
		{
			global::SocketMod_BoatBuildingNettingPoint.lastError = global::ConstructionErrors.MustPlaceOnNetting;
		}
		return false;
	}

	// Token: 0x04002C16 RID: 11286
	private static Translate.Phrase lastError = new Translate.Phrase("", "");
}
