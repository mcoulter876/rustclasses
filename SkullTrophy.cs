using System;
using Facepunch;
using ntw.CurvedTextMeshPro;
using ProtoBuf;
using Rust.UI;
using UnityEngine;

// Token: 0x020003E1 RID: 993
public class SkullTrophy : global::StorageContainer
{
	// Token: 0x0600366E RID: 13934 RVA: 0x00158138 File Offset: 0x00156338
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, base.inventory.GetSlot(0) != null, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600366F RID: 13935 RVA: 0x00158168 File Offset: 0x00156368
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (!info.forDisk)
		{
			if (base.inventory != null && base.inventory.itemList.Count == 1)
			{
				info.msg.skullTrophy = Pool.Get<ProtoBuf.SkullTrophy>();
				info.msg.skullTrophy.playerName = base.inventory.itemList[0].GetName(new bool?(false));
				info.msg.skullTrophy.streamerName = base.inventory.itemList[0].GetName(new bool?(true));
				return;
			}
			if (info.msg.skullTrophy != null)
			{
				info.msg.skullTrophy.playerName = string.Empty;
				info.msg.skullTrophy.streamerName = string.Empty;
			}
		}
	}

	// Token: 0x040021EE RID: 8686
	public RustText NameText;

	// Token: 0x040021EF RID: 8687
	public TextProOnACircle CircleModifier;

	// Token: 0x040021F0 RID: 8688
	public int AngleModifierMinCharCount = 3;

	// Token: 0x040021F1 RID: 8689
	public int AngleModifierMaxCharCount = 20;

	// Token: 0x040021F2 RID: 8690
	public int AngleModifierMinArcAngle = 20;

	// Token: 0x040021F3 RID: 8691
	public int AngleModifierMaxArcAngle = 45;

	// Token: 0x040021F4 RID: 8692
	public float SunsetTime = 18f;

	// Token: 0x040021F5 RID: 8693
	public float SunriseTime = 5f;

	// Token: 0x040021F6 RID: 8694
	public global::RendererLOD SkullRenderer;

	// Token: 0x040021F7 RID: 8695
	public Material[] DaySkull;

	// Token: 0x040021F8 RID: 8696
	public Material[] NightSkull;

	// Token: 0x040021F9 RID: 8697
	public Material[] NoSkull;

	// Token: 0x040021FA RID: 8698
	public const global::BaseEntity.Flags HasSkull = global::BaseEntity.Flags.Reserved1;
}
