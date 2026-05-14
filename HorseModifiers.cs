using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;

// Token: 0x020008CE RID: 2254
public class HorseModifiers : global::BaseModifiers<global::RidableHorse>
{
	// Token: 0x06004C1B RID: 19483 RVA: 0x001BB5C4 File Offset: 0x001B97C4
	public static void AddToHorse(global::RidableHorse horse, List<global::ModifierDefintion> modifiers)
	{
		if (horse == null || horse.modifiers == null || modifiers == null)
		{
			return;
		}
		horse.modifiers.Add(modifiers, 1f, 1f);
	}

	// Token: 0x06004C1C RID: 19484 RVA: 0x001BB5F8 File Offset: 0x001B97F8
	protected override bool IsCompatible(global::Modifier.ModifierType modType)
	{
		return modType - global::Modifier.ModifierType.HorseGallopSpeed <= 1;
	}

	// Token: 0x06004C1D RID: 19485 RVA: 0x001BB604 File Offset: 0x001B9804
	public void SendNetworkUpdateIfDirty(global::RidableHorse horse)
	{
		if (!this.dirty)
		{
			return;
		}
		horse.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		base.SetDirty(false);
	}

	// Token: 0x06004C1E RID: 19486 RVA: 0x001BB620 File Offset: 0x001B9820
	public ProtoBuf.HorseModifiers Save(bool forDisk)
	{
		ProtoBuf.HorseModifiers horseModifiers = Pool.Get<ProtoBuf.HorseModifiers>();
		horseModifiers.modifiers = Pool.Get<List<ProtoBuf.Modifier>>();
		foreach (global::Modifier modifier in this.All)
		{
			if (modifier != null && (!forDisk || modifier.Source != global::Modifier.ModifierSource.Interaction))
			{
				ProtoBuf.Modifier item = modifier.Save();
				horseModifiers.modifiers.Add(item);
			}
		}
		return horseModifiers;
	}

	// Token: 0x06004C1F RID: 19487 RVA: 0x001BB6A0 File Offset: 0x001B98A0
	public void Load(ProtoBuf.HorseModifiers m, bool fromDisk)
	{
		base.RemoveAll();
		if (m == null || m.modifiers == null)
		{
			return;
		}
		foreach (ProtoBuf.Modifier modifier in m.modifiers)
		{
			if (modifier != null && (!fromDisk || modifier.source != 2))
			{
				global::Modifier modifier2 = new global::Modifier();
				modifier2.Init((global::Modifier.ModifierType)modifier.type, (global::Modifier.ModifierSource)modifier.source, modifier.value, modifier.duration, modifier.timeRemaining);
				base.Add(modifier2);
			}
		}
	}
}
