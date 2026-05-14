using System;
using UnityEngine;

// Token: 0x02000879 RID: 2169
public class NPCAutoTurret : global::AutoTurret
{
	// Token: 0x060049EA RID: 18922 RVA: 0x001AFDB4 File Offset: 0x001ADFB4
	public override void ServerInit()
	{
		base.ServerInit();
		base.SetOnline();
		base.SetPeacekeepermode(true);
		this.toCenterMuzzleFromPitch = this.gun_pitch.worldToLocalMatrix * this.centerMuzzle.localToWorldMatrix;
	}

	// Token: 0x060049EB RID: 18923 RVA: 0x001AFDEC File Offset: 0x001ADFEC
	public virtual bool HasAmmo()
	{
		return true;
	}

	// Token: 0x060049EC RID: 18924 RVA: 0x001AFDF0 File Offset: 0x001ADFF0
	public override bool CheckPeekers()
	{
		return false;
	}

	// Token: 0x060049ED RID: 18925 RVA: 0x001AFDF4 File Offset: 0x001ADFF4
	public override float TargetScanRate()
	{
		return 1.25f;
	}

	// Token: 0x060049EE RID: 18926 RVA: 0x001AFDFC File Offset: 0x001ADFFC
	public override bool InFiringArc(global::BaseCombatEntity potentialtarget)
	{
		return true;
	}

	// Token: 0x060049EF RID: 18927 RVA: 0x001AFE00 File Offset: 0x001AE000
	public override float GetMaxAngleForEngagement()
	{
		return 15f;
	}

	// Token: 0x060049F0 RID: 18928 RVA: 0x001AFE08 File Offset: 0x001AE008
	public override bool HasFallbackWeapon()
	{
		return true;
	}

	// Token: 0x060049F1 RID: 18929 RVA: 0x001AFE0C File Offset: 0x001AE00C
	public override Matrix4x4 GetCenterMuzzle()
	{
		if (base.isServer)
		{
			return base.GetCenterMuzzle() * this.toCenterMuzzleFromPitch;
		}
		return this.centerMuzzle.localToWorldMatrix;
	}

	// Token: 0x060049F2 RID: 18930 RVA: 0x001AFE34 File Offset: 0x001AE034
	public override void FireGun(Vector3 targetPos, float aimCone, Transform muzzleToUse = null, global::BaseCombatEntity target = null)
	{
		muzzleToUse = this.muzzleRight;
		base.FireGun(targetPos, aimCone, muzzleToUse, target);
	}

	// Token: 0x060049F3 RID: 18931 RVA: 0x001AFE4C File Offset: 0x001AE04C
	public override bool Ignore(global::BasePlayer player)
	{
		return player is global::ScientistNPC || player is global::BanditGuard;
	}

	// Token: 0x060049F4 RID: 18932 RVA: 0x001AFE64 File Offset: 0x001AE064
	public override bool IsEntityHostile(global::BaseCombatEntity ent)
	{
		global::BasePlayer basePlayer = ent as global::BasePlayer;
		if (basePlayer != null)
		{
			if (basePlayer.IsNpc)
			{
				return !(basePlayer is global::ScientistNPC) && !(basePlayer is global::BanditGuard) && !(basePlayer is global::NPCShopKeeper) && (!(basePlayer is global::BasePet) || base.IsEntityHostile(basePlayer));
			}
			if (basePlayer.IsSleeping() && this.useSleeperHostile && basePlayer.secondsSleeping >= global::NPCAutoTurret.sleeperhostiledelay)
			{
				return true;
			}
		}
		return base.IsEntityHostile(ent);
	}

	// Token: 0x04003648 RID: 13896
	public Transform centerMuzzle;

	// Token: 0x04003649 RID: 13897
	public Transform muzzleLeft;

	// Token: 0x0400364A RID: 13898
	public Transform muzzleRight;

	// Token: 0x0400364B RID: 13899
	public bool useSleeperHostile = true;

	// Token: 0x0400364C RID: 13900
	private bool useLeftMuzzle;

	// Token: 0x0400364D RID: 13901
	[ReplicatedVar(Help = "How many seconds until a sleeping player is considered hostile")]
	public static float sleeperhostiledelay = 1200f;

	// Token: 0x0400364E RID: 13902
	private Matrix4x4 toCenterMuzzleFromPitch;
}
