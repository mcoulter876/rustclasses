using System;
using ConVar;
using UnityEngine;

// Token: 0x02000519 RID: 1305
public class NPCBarricadeTriggerBox : MonoBehaviour
{
	// Token: 0x06003CE5 RID: 15589 RVA: 0x00174CB0 File Offset: 0x00172EB0
	public void Setup(global::Barricade t)
	{
		this.target = t;
		base.transform.SetParent(this.target.transform, false);
		base.gameObject.layer = 18;
		BoxCollider boxCollider = base.gameObject.AddComponent<BoxCollider>();
		boxCollider.isTrigger = true;
		boxCollider.center = Vector3.zero;
		boxCollider.size = Vector3.one * ConVar.AI.npc_door_trigger_size + Vector3.right * this.target.bounds.size.x;
	}

	// Token: 0x06003CE6 RID: 15590 RVA: 0x00174D40 File Offset: 0x00172F40
	private void OnTriggerEnter(Collider other)
	{
		if (this.target == null || this.target.isClient)
		{
			return;
		}
		if (global::NPCBarricadeTriggerBox.playerServerLayer < 0)
		{
			global::NPCBarricadeTriggerBox.playerServerLayer = LayerMask.NameToLayer("Player (Server)");
		}
		if ((other.gameObject.layer & global::NPCBarricadeTriggerBox.playerServerLayer) > 0)
		{
			global::BasePlayer component = other.gameObject.GetComponent<global::BasePlayer>();
			if (component != null && component.IsNpc && !(component is global::BasePet))
			{
				this.target.Kill(global::BaseNetworkable.DestroyMode.Gib);
			}
		}
	}

	// Token: 0x04002802 RID: 10242
	private global::Barricade target;

	// Token: 0x04002803 RID: 10243
	private static int playerServerLayer = -1;
}
