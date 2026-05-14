using System;
using ConVar;
using UnityEngine;

// Token: 0x0200051A RID: 1306
public class NPCDoorTriggerBox : MonoBehaviour
{
	// Token: 0x06003CE9 RID: 15593 RVA: 0x00174DD8 File Offset: 0x00172FD8
	public void Setup(global::Door d)
	{
		this.door = d;
		base.transform.SetParent(this.door.transform, false);
		base.gameObject.layer = 18;
		BoxCollider boxCollider = base.gameObject.AddComponent<BoxCollider>();
		boxCollider.isTrigger = true;
		boxCollider.center = Vector3.zero;
		boxCollider.size = Vector3.one * ConVar.AI.npc_door_trigger_size;
		global::NPCDoorTriggerBox.AllDoors.Add(base.transform.position, this);
	}

	// Token: 0x06003CEA RID: 15594 RVA: 0x00174E58 File Offset: 0x00173058
	private void OnDestroy()
	{
		global::NPCDoorTriggerBox.AllDoors.Remove(base.transform.position, this);
	}

	// Token: 0x06003CEB RID: 15595 RVA: 0x00174E70 File Offset: 0x00173070
	private void OnTriggerEnter(Collider other)
	{
		if (this.door == null || this.door.isClient || this.door.IsLocked())
		{
			return;
		}
		if (!this.door.isSecurityDoor && this.door.IsOpen())
		{
			return;
		}
		if (this.door.isSecurityDoor && !this.door.IsOpen())
		{
			return;
		}
		if (global::NPCDoorTriggerBox.playerServerLayer < 0)
		{
			global::NPCDoorTriggerBox.playerServerLayer = LayerMask.NameToLayer("Player (Server)");
		}
		if ((other.gameObject.layer & global::NPCDoorTriggerBox.playerServerLayer) > 0)
		{
			global::BasePlayer component = other.gameObject.GetComponent<global::BasePlayer>();
			if (component != null && component.IsNpc && !this.door.isSecurityDoor)
			{
				this.door.SetOpen(true, false);
			}
		}
	}

	// Token: 0x06003CEC RID: 15596 RVA: 0x00174F40 File Offset: 0x00173140
	public void TryOpenDoorFor(global::BaseEntity entity)
	{
		if (this.door == null || this.door.isClient || this.door.IsLocked() || this.door.IsOpen() || this.door.isSecurityDoor)
		{
			return;
		}
		if (Vector3.Distance(entity.transform.position, base.transform.position) > ConVar.AI.npc_door_trigger_size * 2f)
		{
			return;
		}
		this.door.SetOpen(true, false);
	}

	// Token: 0x04002804 RID: 10244
	private global::Door door;

	// Token: 0x04002805 RID: 10245
	private static int playerServerLayer = -1;

	// Token: 0x04002806 RID: 10246
	public static global::SparseGrid<global::NPCDoorTriggerBox> AllDoors = new global::SparseGrid<global::NPCDoorTriggerBox>(32);
}
