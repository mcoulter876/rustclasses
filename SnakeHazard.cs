using System;
using System.Collections.Generic;
using Network;
using UnityEngine;

// Token: 0x020002BC RID: 700
public class SnakeHazard : global::WildlifeHazard
{
	// Token: 0x06002DBA RID: 11706 RVA: 0x001224D0 File Offset: 0x001206D0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SnakeHazard.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002DBB RID: 11707 RVA: 0x00122510 File Offset: 0x00120710
	protected override void OnHazardFailed(global::BasePlayer player)
	{
		base.OnHazardFailed(player);
		if (player == null)
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.Player("CL_SnakeHazardFailed", player));
		if (!global::GamePhysics.LineOfSight(base.transform.position + Vector3.up * 0.25f, player.transform.position + Vector3.up * 0.25f, 1075904769, null))
		{
			return;
		}
		this.playerToAttack = player;
		base.Invoke(new Action(this.ApplyAttackToPlayer), 0.3f);
		base.ClientRPC(global::RpcTarget.NetworkGroup("CL_Attack"));
	}

	// Token: 0x06002DBC RID: 11708 RVA: 0x001225BC File Offset: 0x001207BC
	private void ApplyAttackToPlayer()
	{
		if (this.playerToAttack == null)
		{
			return;
		}
		if (!this.playerToAttack.OnAttacked(this.Damage, this.DamageType, this, false))
		{
			this.playerToAttack = null;
			return;
		}
		if (this.FailModifierEffects != null && this.playerToAttack.modifiers != null)
		{
			this.playerToAttack.modifiers.Add(this.FailModifierEffects, 1f, 1f);
		}
		this.playerToAttack = null;
	}

	// Token: 0x06002DBD RID: 11709 RVA: 0x00122640 File Offset: 0x00120840
	public override void StartReposition()
	{
		base.StartReposition();
		if (base.IsCorpse)
		{
			return;
		}
		if (base.isServer)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("CL_RepositionDisappear"), this.repositionTo);
		}
		base.InvokeRepeating(new Action(this.SlitherTick), 0.2f, this.slitherRate);
		base.Invoke(new Action(this.StartDelayedTeleport), this.SlitherDuration + 0.2f);
	}

	// Token: 0x06002DBE RID: 11710 RVA: 0x001226B8 File Offset: 0x001208B8
	private void SlitherTick()
	{
		Vector3 vector = Vector3.MoveTowards(base.transform.position, this.repositionTo, this.SlitherSpeed * this.slitherRate);
		RaycastHit raycastHit;
		if (Physics.Raycast(vector + Vector3.up * 1f, Vector3.down, out raycastHit, 5f, 8388608))
		{
			vector = raycastHit.point;
		}
		base.transform.position = vector;
		try
		{
			this.syncPosition = true;
			base.NetworkPositionTick();
		}
		finally
		{
			this.syncPosition = false;
		}
	}

	// Token: 0x06002DBF RID: 11711 RVA: 0x00122754 File Offset: 0x00120954
	private void StartDelayedTeleport()
	{
		if (base.IsCorpse)
		{
			return;
		}
		base.CancelInvoke(new Action(this.SlitherTick));
		base.SetFlag(global::BaseEntity.Flags.Disabled, true, false, true);
		base.Invoke(new Action(this.EndDelayedTeleport), 2f);
	}

	// Token: 0x06002DC0 RID: 11712 RVA: 0x00122794 File Offset: 0x00120994
	private void EndDelayedTeleport()
	{
		base.SetFlag(global::BaseEntity.Flags.Disabled, false, false, true);
		this.ServerPosition = this.repositionTo;
		base.SendNetworkUpdate_Position();
		if (base.isServer)
		{
			if (this.PrefabRepositionEffect != null && this.PrefabRepositionEffect.isValid)
			{
				global::Effect.server.Run(this.PrefabReappearEffect.resourcePath, this.ServerPosition, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
			}
			base.ClientRPC(global::RpcTarget.NetworkGroup("CL_RepositionReappear"), this.repositionLookAtPos);
		}
	}

	// Token: 0x06002DC1 RID: 11713 RVA: 0x00122814 File Offset: 0x00120A14
	protected override bool ShouldStartHazard(global::BasePlayer player)
	{
		return base.ShouldStartHazard(player) && !base.IsInvoking(new Action(this.SlitherTick)) && !base.IsInvoking(new Action(this.StartDelayedTeleport)) && !base.IsInvoking(new Action(this.EndDelayedTeleport));
	}

	// Token: 0x06002DC2 RID: 11714 RVA: 0x00122870 File Offset: 0x00120A70
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		this.CancelSnakeInvokes();
	}

	// Token: 0x06002DC3 RID: 11715 RVA: 0x00122880 File Offset: 0x00120A80
	public override void OnKilled()
	{
		base.OnKilled();
		this.CancelSnakeInvokes();
	}

	// Token: 0x06002DC4 RID: 11716 RVA: 0x00122890 File Offset: 0x00120A90
	private void CancelSnakeInvokes()
	{
		base.CancelInvoke(new Action(this.SlitherTick));
		base.CancelInvoke(new Action(this.StartDelayedTeleport));
		base.CancelInvoke(new Action(this.EndDelayedTeleport));
		base.CancelInvoke(new Action(this.ApplyAttackToPlayer));
	}

	// Token: 0x0400198D RID: 6541
	public static Translate.Phrase SnakeHazardFailedTipPhrase = new Translate.Phrase("toast.snake_hazard_failed", "Jump immediately when a Snake hisses to avoid its attack.");

	// Token: 0x0400198E RID: 6542
	[ServerVar(Help = "Population active on the server, per square km", ShowInAdminUI = true)]
	public static float Population = 5f;

	// Token: 0x0400198F RID: 6543
	public List<global::ModifierDefintion> FailModifierEffects;

	// Token: 0x04001990 RID: 6544
	private global::BasePlayer playerToAttack;

	// Token: 0x04001991 RID: 6545
	private float slitherRate = 0.05f;
}
