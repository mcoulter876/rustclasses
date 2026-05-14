using System;
using UnityEngine;

// Token: 0x02000C37 RID: 3127
public class ItemModConversation : global::ItemMod
{
	// Token: 0x06005B97 RID: 23447 RVA: 0x00206F44 File Offset: 0x00205144
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		if (command == "squak")
		{
			if (this.squakEffect.isValid)
			{
				global::Effect.server.Run(this.squakEffect.resourcePath, player.eyes.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
			}
			Debug.Log("Starting conversation");
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.conversationEntity.resourcePath, player.transform.position + Vector3.up * -2f, default(Quaternion), true);
			baseEntity.GetComponent<global::NPCMissionProvider>().conversations[0] = this.conversationData;
			baseEntity.Spawn();
			baseEntity.Invoke("Kill", 600f);
		}
	}

	// Token: 0x040049AE RID: 18862
	public static readonly Translate.Phrase SquakTitle = new Translate.Phrase("squak", "MISSING SQUAK PHRASE");

	// Token: 0x040049AF RID: 18863
	public static readonly Translate.Phrase SquakDesc = new Translate.Phrase("squak_desc", "MISSING SQUAK DESC PHRASE");

	// Token: 0x040049B0 RID: 18864
	public global::ConversationData conversationData;

	// Token: 0x040049B1 RID: 18865
	public global::GameObjectRef conversationEntity;

	// Token: 0x040049B2 RID: 18866
	public global::GameObjectRef squakEffect;
}
