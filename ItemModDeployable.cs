using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000C3C RID: 3132
public class ItemModDeployable : MonoBehaviour
{
	// Token: 0x06005BA7 RID: 23463 RVA: 0x002075F0 File Offset: 0x002057F0
	public global::Deployable GetDeployable(global::BaseEntity entity)
	{
		if (entity.gameManager.FindPrefab(this.entityPrefab.resourcePath) == null)
		{
			return null;
		}
		return entity.prefabAttribute.Find<global::Deployable>(this.entityPrefab.resourceID);
	}

	// Token: 0x06005BA8 RID: 23464 RVA: 0x00207628 File Offset: 0x00205828
	internal void OnDeployed(global::BaseEntity ent, global::BasePlayer player)
	{
		if (player.IsValid() && !string.IsNullOrEmpty(this.UnlockAchievement))
		{
			player.GiveAchievement(this.UnlockAchievement, false);
		}
		global::BuildingPrivlidge buildingPrivlidge = ent as global::BuildingPrivlidge;
		if (buildingPrivlidge != null)
		{
			if (Interface.CallHook("OnCupboardAuthorize", buildingPrivlidge, player) != null)
			{
				return;
			}
			buildingPrivlidge.AddPlayer(player, player.userID);
		}
	}

	// Token: 0x040049C0 RID: 18880
	public global::GameObjectRef entityPrefab = new global::GameObjectRef();

	// Token: 0x040049C1 RID: 18881
	[Header("Tooltips")]
	public bool showCrosshair;

	// Token: 0x040049C2 RID: 18882
	public string UnlockAchievement;
}
