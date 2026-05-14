using System;
using Rust;
using UnityEngine;

// Token: 0x02000928 RID: 2344
public class BatteringRamHead : global::BaseCombatEntity
{
	// Token: 0x06004D80 RID: 19840 RVA: 0x001C1DC0 File Offset: 0x001BFFC0
	public bool CanBeUsed()
	{
		return base.health > this.brokenHealthThreshold;
	}

	// Token: 0x06004D81 RID: 19841 RVA: 0x001C1DD0 File Offset: 0x001BFFD0
	public override void OnRepair()
	{
		base.OnRepair();
		this.UpdateBrokenFlag();
	}

	// Token: 0x06004D82 RID: 19842 RVA: 0x001C1DE0 File Offset: 0x001BFFE0
	public override void OnRepairFinished(global::BasePlayer player)
	{
		base.OnRepairFinished(player);
		this.UpdateBrokenFlag();
	}

	// Token: 0x06004D83 RID: 19843 RVA: 0x001C1DF0 File Offset: 0x001BFFF0
	public override void OnHealthChanged(float oldvalue, float newvalue)
	{
		base.OnHealthChanged(oldvalue, newvalue);
		this.UpdateDamageFlags();
	}

	// Token: 0x06004D84 RID: 19844 RVA: 0x001C1E00 File Offset: 0x001C0000
	private void UpdateDamageFlags()
	{
		float healthFraction = base.healthFraction;
		base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved7, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved8, false, false, true);
		if (healthFraction <= 0.1f)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved8, true, false, true);
			return;
		}
		if (healthFraction <= 0.5f)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved7, true, false, true);
			return;
		}
		if (healthFraction <= 0.75f)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved6, true, false, true);
		}
	}

	// Token: 0x06004D85 RID: 19845 RVA: 0x001C1E84 File Offset: 0x001C0084
	private void UpdateBrokenFlag()
	{
		if (this.CanBeUsed())
		{
			this.batteringRamOwner.SetFlag(global::BaseEntity.Flags.Broken, false, false, true);
			base.SetFlag(global::BaseEntity.Flags.Broken, false, false, true);
		}
	}

	// Token: 0x06004D86 RID: 19846 RVA: 0x001C1EB0 File Offset: 0x001C00B0
	public override float GetDamageRepairCooldown()
	{
		return 0f;
	}

	// Token: 0x06004D87 RID: 19847 RVA: 0x001C1EB8 File Offset: 0x001C00B8
	public void TakeDamage(float damage)
	{
		damage = Mathf.Min(damage, base.health - 10f);
		base.Hurt(damage, Rust.DamageType.Blunt, this, false);
		if (!this.CanBeUsed())
		{
			this.batteringRamOwner.SetFlag(global::BaseEntity.Flags.Broken, true, false, true);
			base.SetFlag(global::BaseEntity.Flags.Broken, true, false, true);
		}
	}

	// Token: 0x06004D88 RID: 19848 RVA: 0x001C1F10 File Offset: 0x001C0110
	[ServerVar]
	public static void hurt(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer == null)
		{
			return;
		}
		if (!basePlayer.IsAdmin)
		{
			return;
		}
		float @float = arg.GetFloat(0, 0f);
		foreach (global::BatteringRamHead batteringRamHead in global::BaseEntity.Util.FindAll<global::BatteringRamHead>())
		{
			if (batteringRamHead.isServer && Vector3.Distance(batteringRamHead.transform.position, basePlayer.transform.position) <= 10f)
			{
				batteringRamHead.TakeDamage(@float);
			}
		}
	}

	// Token: 0x04003ABF RID: 15039
	public float damagedHealthThreshold = 100f;

	// Token: 0x04003AC0 RID: 15040
	public float brokenHealthThreshold = 20f;

	// Token: 0x04003AC1 RID: 15041
	public Collider serverCollider;

	// Token: 0x04003AC2 RID: 15042
	[HideInInspector]
	public global::BatteringRam batteringRamOwner;

	// Token: 0x04003AC3 RID: 15043
	[HideInInspector]
	public global::DamageRenderer damageRenderer;

	// Token: 0x04003AC4 RID: 15044
	public const global::BaseEntity.Flags Flags_DamagedLow = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04003AC5 RID: 15045
	public const global::BaseEntity.Flags Flags_DamagedMid = global::BaseEntity.Flags.Reserved7;

	// Token: 0x04003AC6 RID: 15046
	public const global::BaseEntity.Flags Flags_DamagedHeavy = global::BaseEntity.Flags.Reserved8;
}
