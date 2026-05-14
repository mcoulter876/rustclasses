using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000A42 RID: 2626
public class TriggeredEventPrefab : global::TriggeredEvent
{
	// Token: 0x0600534B RID: 21323 RVA: 0x001DC9B0 File Offset: 0x001DABB0
	public override void RunEvent()
	{
		if (Interface.CallHook("OnEventTrigger", this) != null)
		{
			return;
		}
		Debug.Log("[event] " + this.targetPrefab.resourcePath);
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.targetPrefab.resourcePath, default(Vector3), default(Quaternion), true);
		if (baseEntity)
		{
			baseEntity.SendMessage("TriggeredEventSpawn", SendMessageOptions.DontRequireReceiver);
			baseEntity.Spawn();
			baseEntity.SendMessage("TriggeredEventPostSpawn", SendMessageOptions.DontRequireReceiver);
			this.spawnedEntity = baseEntity;
			if (this.shouldBroadcastSpawn)
			{
				foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
				{
					if (basePlayer && basePlayer.IsConnected && !basePlayer.IsInTutorial)
					{
						basePlayer.ShowToast(global::GameTip.Styles.Server_Event, this.spawnPhrase, false, Array.Empty<string>());
					}
				}
			}
		}
	}

	// Token: 0x0600534C RID: 21324 RVA: 0x001DCAB8 File Offset: 0x001DACB8
	public override void Kill()
	{
		if (this.spawnedEntity == null)
		{
			return;
		}
		base.Kill();
		this.spawnedEntity.Kill(global::BaseNetworkable.DestroyMode.None);
		this.spawnedEntity = null;
		Debug.Log("Killed " + base.name);
	}

	// Token: 0x04004123 RID: 16675
	public global::GameObjectRef targetPrefab;

	// Token: 0x04004124 RID: 16676
	public bool shouldBroadcastSpawn;

	// Token: 0x04004125 RID: 16677
	public Translate.Phrase spawnPhrase;

	// Token: 0x04004126 RID: 16678
	public global::BaseEntity spawnedEntity;
}
