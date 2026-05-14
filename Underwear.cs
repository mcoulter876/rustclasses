using System;
using UnityEngine;

// Token: 0x02000FEE RID: 4078
[CreateAssetMenu(menuName = "Rust/Underwear")]
public class Underwear : ScriptableObject
{
	// Token: 0x060069FB RID: 27131 RVA: 0x00268EDC File Offset: 0x002670DC
	public uint GetID()
	{
		return global::StringPool.Get(this.shortname);
	}

	// Token: 0x060069FC RID: 27132 RVA: 0x00268EEC File Offset: 0x002670EC
	public bool HasMaleParts()
	{
		return this.replacementsMale.Length != 0;
	}

	// Token: 0x060069FD RID: 27133 RVA: 0x00268EF8 File Offset: 0x002670F8
	public bool HasFemaleParts()
	{
		return this.replacementsFemale.Length != 0;
	}

	// Token: 0x060069FE RID: 27134 RVA: 0x00268F04 File Offset: 0x00267104
	public bool ValidForPlayer(global::BasePlayer player)
	{
		if (this.HasMaleParts() && this.HasFemaleParts())
		{
			return true;
		}
		bool flag = global::Underwear.IsFemale(player);
		return (flag && this.HasFemaleParts()) || (!flag && this.HasMaleParts());
	}

	// Token: 0x060069FF RID: 27135 RVA: 0x00268F48 File Offset: 0x00267148
	public static bool IsFemale(global::BasePlayer player)
	{
		ulong num = player.userID.Get();
		ulong num2 = 4332UL;
		UnityEngine.Random.State state = UnityEngine.Random.state;
		UnityEngine.Random.InitState((int)(num2 + num));
		float num3 = UnityEngine.Random.Range(0f, 1f);
		UnityEngine.Random.state = state;
		return num3 > 0.5f;
	}

	// Token: 0x06006A00 RID: 27136 RVA: 0x00268F94 File Offset: 0x00267194
	public static bool Validate(global::Underwear underwear, global::BasePlayer player)
	{
		if (underwear == null)
		{
			return true;
		}
		if (!underwear.ValidForPlayer(player))
		{
			return false;
		}
		if (underwear.adminOnly && (!player.IsAdmin || !player.IsDeveloper))
		{
			return false;
		}
		bool flag = underwear.steamItem == null || player.blueprints.steamInventory.HasItem(underwear.steamItem.id);
		bool flag2 = false;
		if (player.isServer && (underwear.steamDLC == null || underwear.steamDLC.HasLicense(player.userID)))
		{
			flag2 = true;
		}
		return flag && flag2;
	}

	// Token: 0x04005A9E RID: 23198
	public string shortname = "";

	// Token: 0x04005A9F RID: 23199
	public Translate.Phrase displayName;

	// Token: 0x04005AA0 RID: 23200
	public Sprite icon;

	// Token: 0x04005AA1 RID: 23201
	public Sprite iconFemale;

	// Token: 0x04005AA2 RID: 23202
	public global::SkinReplacement[] replacementsMale;

	// Token: 0x04005AA3 RID: 23203
	public global::SkinReplacement[] replacementsFemale;

	// Token: 0x04005AA4 RID: 23204
	[Tooltip("User can craft this item on any server if they have this steam item")]
	public global::SteamInventoryItem steamItem;

	// Token: 0x04005AA5 RID: 23205
	[Tooltip("User can craft this item if they have this DLC purchased")]
	public global::SteamDLCItem steamDLC;

	// Token: 0x04005AA6 RID: 23206
	public bool adminOnly;
}
