using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Rust;
using Spatial;
using UnityEngine;

// Token: 0x0200017E RID: 382
public class CeilingLight : global::IOEntity
{
	// Token: 0x06001CF1 RID: 7409 RVA: 0x000AF890 File Offset: 0x000ADA90
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("CeilingLight.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001CF2 RID: 7410 RVA: 0x000AF8D0 File Offset: 0x000ADAD0
	public override int ConsumptionAmount()
	{
		return this.consumptionAmount;
	}

	// Token: 0x06001CF3 RID: 7411 RVA: 0x000AF8D8 File Offset: 0x000ADAD8
	public override void OnAttacked(global::HitInfo info)
	{
		if (base.isServer)
		{
			float d = 3f * (info.damageTypes.Total() / 50f);
			NetworkableId arg = (info.Initiator != null && info.Initiator is global::BasePlayer && !info.IsPredicting) ? info.Initiator.net.ID : default(NetworkableId);
			base.ClientRPC(global::RpcTarget.NetworkGroup("ClientPhysPush"), arg, info.attackNormal * d, info.HitPositionWorld);
			this.MarkRecentlyHit();
		}
		base.OnAttacked(info);
	}

	// Token: 0x06001CF4 RID: 7412 RVA: 0x000AF978 File Offset: 0x000ADB78
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		this.MarkRecentlyHit();
	}

	// Token: 0x06001CF5 RID: 7413 RVA: 0x000AF98C File Offset: 0x000ADB8C
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
		bool flag = base.IsOn();
		bool flag2 = this.IsPowered();
		if (flag != flag2)
		{
			base.SetFlag(global::BaseEntity.Flags.On, flag2, false, false);
			base.SendNetworkUpdate_Flags();
			if (flag2)
			{
				this.LightsOn();
				return;
			}
			this.LightsOff();
		}
	}

	// Token: 0x06001CF6 RID: 7414 RVA: 0x000AF9D4 File Offset: 0x000ADBD4
	public override void Hurt(global::HitInfo info)
	{
		if (base.isServer)
		{
			if (info.damageTypes.Has(Rust.DamageType.Explosion))
			{
				base.ClientRPC(global::RpcTarget.NetworkGroup("ClientPhysPush"), default(NetworkableId), info.attackNormal * 3f * (info.damageTypes.Total() / 50f), info.HitPositionWorld);
				this.MarkRecentlyHit();
			}
			base.Hurt(info);
		}
	}

	// Token: 0x06001CF7 RID: 7415 RVA: 0x000AFA4C File Offset: 0x000ADC4C
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		this.RefreshGrowables();
	}

	// Token: 0x06001CF8 RID: 7416 RVA: 0x000AFA5C File Offset: 0x000ADC5C
	private void RefreshGrowables()
	{
		List<global::GrowableEntity> list = Facepunch.Pool.Get<List<global::GrowableEntity>>();
		global::Vis.Entities<global::GrowableEntity>(base.transform.position + new Vector3(0f, -ConVar.Server.ceilingLightHeightOffset, 0f), ConVar.Server.ceilingLightGrowableRange, list, 524288, QueryTriggerInteraction.Collide);
		List<global::PlanterBox> list2 = Facepunch.Pool.Get<List<global::PlanterBox>>();
		foreach (global::GrowableEntity growableEntity in list)
		{
			if (growableEntity.isServer)
			{
				global::PlanterBox planter = growableEntity.GetPlanter();
				if (planter != null && !list2.Contains(planter))
				{
					list2.Add(planter);
					planter.ForceLightUpdate();
				}
				growableEntity.CalculateQualities(false, true, false);
				growableEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::PlanterBox>(ref list2);
		Facepunch.Pool.FreeUnmanaged<global::GrowableEntity>(ref list);
	}

	// Token: 0x06001CF9 RID: 7417 RVA: 0x000AFB38 File Offset: 0x000ADD38
	private void LightsOn()
	{
		if (this.shouldAffectGrowables)
		{
			this.RefreshGrowables();
		}
	}

	// Token: 0x06001CFA RID: 7418 RVA: 0x000AFB48 File Offset: 0x000ADD48
	private void LightsOff()
	{
		if (this.shouldAffectGrowables)
		{
			this.RefreshGrowables();
		}
	}

	// Token: 0x06001CFB RID: 7419 RVA: 0x000AFB58 File Offset: 0x000ADD58
	private void MarkRecentlyHit()
	{
		if (this.resetHitAction == null)
		{
			this.resetHitAction = new Action(this.ResetRecentlyHit);
		}
		base.CancelInvoke(this.resetHitAction);
		base.Invoke(this.resetHitAction, 15f);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
	}

	// Token: 0x06001CFC RID: 7420 RVA: 0x000AFBAC File Offset: 0x000ADDAC
	private void ResetRecentlyHit()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
	}

	// Token: 0x06001CFD RID: 7421 RVA: 0x000AFBBC File Offset: 0x000ADDBC
	public override void ServerInit()
	{
		base.ServerInit();
		Vector3 position = base.transform.position;
		global::CeilingLight.FarmLightGrid.Add(this, position.x, position.z);
	}

	// Token: 0x06001CFE RID: 7422 RVA: 0x000AFBF4 File Offset: 0x000ADDF4
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::CeilingLight.FarmLightGrid.Remove(this);
	}

	// Token: 0x04000D33 RID: 3379
	public float pushScale = 2f;

	// Token: 0x04000D34 RID: 3380
	public Rigidbody MovingJoint;

	// Token: 0x04000D35 RID: 3381
	public bool UseLowerSleepLimits;

	// Token: 0x04000D36 RID: 3382
	public global::TransformLineRenderer[] lines;

	// Token: 0x04000D37 RID: 3383
	[Space]
	public bool shouldAffectGrowables = true;

	// Token: 0x04000D38 RID: 3384
	public int consumptionAmount = 2;

	// Token: 0x04000D39 RID: 3385
	public const global::BaseEntity.Flags RecentlyHit = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04000D3A RID: 3386
	private Action resetHitAction;

	// Token: 0x04000D3B RID: 3387
	public static Grid<global::CeilingLight> FarmLightGrid = new Grid<global::CeilingLight>(32, 8096f);
}
