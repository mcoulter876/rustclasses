using System;
using Rust;
using UnityEngine;

// Token: 0x02000C60 RID: 3168
public class ItemModSound : global::ItemMod
{
	// Token: 0x06005C03 RID: 23555 RVA: 0x00209080 File Offset: 0x00207280
	public override void OnParentChanged(global::Item item)
	{
		if (Rust.Application.isLoadingSave)
		{
			return;
		}
		if (this.actionType == global::ItemModSound.Type.OnAttachToWeapon)
		{
			if (item.parentItem == null)
			{
				return;
			}
			if (item.parentItem.info.category != global::ItemCategory.Weapon)
			{
				return;
			}
			global::ItemContainer rootContainer = item.parentItem.GetRootContainer();
			if (rootContainer == null)
			{
				return;
			}
			global::BasePlayer ownerPlayer = rootContainer.GetOwnerPlayer();
			if (ownerPlayer == null)
			{
				return;
			}
			if (ownerPlayer.IsNpc)
			{
				return;
			}
			global::Effect.server.Run(this.effect.resourcePath, ownerPlayer, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x04004A41 RID: 19009
	public global::GameObjectRef effect = new global::GameObjectRef();

	// Token: 0x04004A42 RID: 19010
	public global::ItemModSound.Type actionType;

	// Token: 0x02000C61 RID: 3169
	public enum Type
	{
		// Token: 0x04004A44 RID: 19012
		OnAttachToWeapon
	}
}
