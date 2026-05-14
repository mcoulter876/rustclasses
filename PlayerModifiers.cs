using System;
using System.Collections.Generic;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000276 RID: 630
public class PlayerModifiers : global::BaseModifiers<global::BasePlayer>
{
	// Token: 0x06002941 RID: 10561 RVA: 0x0010594C File Offset: 0x00103B4C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PlayerModifiers.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002942 RID: 10562 RVA: 0x0010598C File Offset: 0x00103B8C
	public static void AddToPlayer(global::BasePlayer player, List<global::ModifierDefintion> modifiers, float effectScale = 1f, float durationScale = 1f)
	{
		if (player == null || player.modifiers == null || modifiers == null)
		{
			return;
		}
		player.modifiers.Add(modifiers, effectScale, durationScale);
	}

	// Token: 0x06002943 RID: 10563 RVA: 0x001059B8 File Offset: 0x00103BB8
	protected override bool IsCompatible(global::Modifier.ModifierType modType)
	{
		return modType - global::Modifier.ModifierType.HorseGallopSpeed > 1;
	}

	// Token: 0x06002944 RID: 10564 RVA: 0x001059C4 File Offset: 0x00103BC4
	public override void ServerUpdate(global::BaseCombatEntity ownerEntity)
	{
		base.ServerUpdate(ownerEntity);
		this.SendChangesToClient();
	}

	// Token: 0x06002945 RID: 10565 RVA: 0x001059D4 File Offset: 0x00103BD4
	public ProtoBuf.PlayerModifiers Save(bool forDisk)
	{
		ProtoBuf.PlayerModifiers playerModifiers = Pool.Get<ProtoBuf.PlayerModifiers>();
		playerModifiers.modifiers = Pool.Get<List<ProtoBuf.Modifier>>();
		float value = base.GetValue(global::Modifier.ModifierType.DigestionBoost, 1f);
		foreach (global::Modifier modifier in this.All)
		{
			if (modifier != null && (!forDisk || modifier.Source != global::Modifier.ModifierSource.Interaction))
			{
				ProtoBuf.Modifier modifier2 = modifier.Save();
				if (!forDisk && value > 1f && base.IsModifierCompatibleWithDigestionBoost(modifier.Type))
				{
					modifier2.duration *= value - 1f;
					modifier2.timeRemaining *= (double)(value - 1f);
					modifier2.value *= value;
				}
				playerModifiers.modifiers.Add(modifier2);
			}
		}
		return playerModifiers;
	}

	// Token: 0x06002946 RID: 10566 RVA: 0x00105ABC File Offset: 0x00103CBC
	public void Load(ProtoBuf.PlayerModifiers m, bool fromDisk)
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

	// Token: 0x06002947 RID: 10567 RVA: 0x00105B5C File Offset: 0x00103D5C
	protected override int GetMaxModifierCount(global::Modifier modifier)
	{
		global::ModifierLimit modifierLimitForSourceAndType = this.GetModifierLimitForSourceAndType(modifier);
		if (modifierLimitForSourceAndType != null)
		{
			return modifierLimitForSourceAndType.MaxApplications;
		}
		return base.GetMaxModifierCount(modifier);
	}

	// Token: 0x06002948 RID: 10568 RVA: 0x00105B84 File Offset: 0x00103D84
	protected override float GetClampedValue(global::Modifier modifier, float value)
	{
		global::ModifierLimits modifierLimitsForType = this.GetModifierLimitsForType(modifier);
		if (modifierLimitsForType != null)
		{
			return Mathf.Clamp(value, modifierLimitsForType.minValue, modifierLimitsForType.maxValue);
		}
		return value;
	}

	// Token: 0x06002949 RID: 10569 RVA: 0x00105BB0 File Offset: 0x00103DB0
	protected global::ModifierLimit GetModifierLimitForSourceAndType(global::Modifier modifier)
	{
		if (this.Limits != null)
		{
			foreach (global::ModifierLimits modifierLimits in this.Limits)
			{
				if (modifierLimits != null && modifierLimits.type == modifier.Type)
				{
					foreach (global::ModifierLimit modifierLimit in modifierLimits.limits)
					{
						if (modifierLimit != null && modifierLimit.source == modifier.Source)
						{
							return modifierLimit;
						}
					}
				}
			}
		}
		return null;
	}

	// Token: 0x0600294A RID: 10570 RVA: 0x00105C70 File Offset: 0x00103E70
	protected global::ModifierLimits GetModifierLimitsForType(global::Modifier modifier)
	{
		if (this.Limits != null)
		{
			foreach (global::ModifierLimits modifierLimits in this.Limits)
			{
				if (modifierLimits != null && modifierLimits.type == modifier.Type)
				{
					return modifierLimits;
				}
			}
		}
		return null;
	}

	// Token: 0x0600294B RID: 10571 RVA: 0x00105CDC File Offset: 0x00103EDC
	public void SendChangesToClient()
	{
		if (!this.dirty)
		{
			return;
		}
		base.SetDirty(false);
		using (ProtoBuf.PlayerModifiers playerModifiers = this.Save(false))
		{
			base.baseEntity.ClientRPC(global::RpcTarget.Player("UpdateModifiers", base.baseEntity), playerModifiers);
		}
	}

	// Token: 0x0400168A RID: 5770
	public List<global::ModifierLimits> Limits;
}
