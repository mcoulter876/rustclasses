using System;
using UnityEngine;

// Token: 0x02000C4F RID: 3151
public class ItemModMenuOption : global::ItemMod
{
	// Token: 0x06005BD5 RID: 23509 RVA: 0x002081DC File Offset: 0x002063DC
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		if (command != this.commandName)
		{
			return;
		}
		if (!this.actionTarget.CanDoAction(item, player))
		{
			return;
		}
		this.actionTarget.DoAction(item, player);
	}

	// Token: 0x06005BD6 RID: 23510 RVA: 0x0020820C File Offset: 0x0020640C
	private void OnValidate()
	{
		if (this.actionTarget == null)
		{
			Debug.LogWarning("ItemModMenuOption: actionTarget is null!", base.gameObject);
		}
		if (string.IsNullOrEmpty(this.commandName))
		{
			Debug.LogWarning("ItemModMenuOption: commandName can't be empty!", base.gameObject);
		}
		if (this.option.icon == null)
		{
			Debug.LogWarning("No icon set for ItemModMenuOption " + base.gameObject.name, base.gameObject);
		}
	}

	// Token: 0x040049F7 RID: 18935
	public string commandName;

	// Token: 0x040049F8 RID: 18936
	public global::ItemMod actionTarget;

	// Token: 0x040049F9 RID: 18937
	public global::BaseEntity.Menu.Option option;

	// Token: 0x040049FA RID: 18938
	[Tooltip("If true, this is the command that will run when an item is 'selected' on the toolbar")]
	public bool isPrimaryOption = true;

	// Token: 0x040049FB RID: 18939
	[Header("Still shows when disabled")]
	[Space(10f)]
	public bool showDisabled = true;

	// Token: 0x040049FC RID: 18940
	public global::ItemModMenuOption.DisabledTooltipOption disabledTooltipDescription;

	// Token: 0x02000C50 RID: 3152
	public enum DisabledTooltipOption
	{
		// Token: 0x040049FE RID: 18942
		CANT_USE_WHILE_HANDS_OCCUPIED,
		// Token: 0x040049FF RID: 18943
		DISABLED
	}
}
