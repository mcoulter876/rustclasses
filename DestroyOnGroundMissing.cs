using System;
using ConVar;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000A8B RID: 2699
public class DestroyOnGroundMissing : MonoBehaviour, IServerComponent
{
	// Token: 0x06005481 RID: 21633 RVA: 0x001E2EBC File Offset: 0x001E10BC
	private void OnGroundMissing()
	{
		global::BaseEntity baseEntity = base.gameObject.ToBaseEntity(false);
		if (baseEntity != null)
		{
			if (Interface.CallHook("OnEntityGroundMissing", baseEntity) != null)
			{
				return;
			}
			global::BaseCombatEntity baseCombatEntity = baseEntity as global::BaseCombatEntity;
			if (ConVar.Stability.log_ground_missing_death)
			{
				Debug.Log(string.Format("Killing '{0}' at position {1} due to ground missing", baseEntity.ToString(), base.transform.position));
			}
			if (baseCombatEntity != null)
			{
				baseCombatEntity.Die(null);
				return;
			}
			baseEntity.Kill(global::BaseNetworkable.DestroyMode.Gib);
		}
	}
}
