using System;
using ConVar;
using Network;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000077 RID: 119
public class Anchor : global::DecayEntity, IBoatBuildingPiece
{
	// Token: 0x06000E57 RID: 3671 RVA: 0x0004B550 File Offset: 0x00049750
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Anchor.OnRpcMessage", 0))
		{
			if (rpc == 3949891756U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - LowerAnchor ");
				}
				using (TimeWarning.New("LowerAnchor", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3949891756U, "LowerAnchor", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3949891756U, "LowerAnchor", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.LowerAnchor(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in LowerAnchor", true);
					}
				}
				return true;
			}
			if (rpc == 1507568190U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RaiseAnchor ");
				}
				using (TimeWarning.New("RaiseAnchor", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1507568190U, "RaiseAnchor", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1507568190U, "RaiseAnchor", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RaiseAnchor(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RaiseAnchor", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000059 RID: 89
	// (get) Token: 0x06000E58 RID: 3672 RVA: 0x0004B8A4 File Offset: 0x00049AA4
	public bool Lowering
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved12);
		}
	}

	// Token: 0x1700005A RID: 90
	// (get) Token: 0x06000E59 RID: 3673 RVA: 0x0004B8B4 File Offset: 0x00049AB4
	public bool Raising
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved13);
		}
	}

	// Token: 0x1700005B RID: 91
	// (get) Token: 0x06000E5A RID: 3674 RVA: 0x0004B8C4 File Offset: 0x00049AC4
	public bool Lowered
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved3);
		}
	}

	// Token: 0x1700005C RID: 92
	// (get) Token: 0x06000E5B RID: 3675 RVA: 0x0004B8D4 File Offset: 0x00049AD4
	public bool Anchoring
	{
		get
		{
			return this.Lowered && base.HasFlag(global::BaseEntity.Flags.On);
		}
	}

	// Token: 0x06000E5C RID: 3676 RVA: 0x0004B8E8 File Offset: 0x00049AE8
	public override void ServerInit()
	{
		base.ServerInit();
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved13, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved12, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x06000E5D RID: 3677 RVA: 0x0004B928 File Offset: 0x00049B28
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (base.isServer && info.fromDisk)
		{
			this.LowerAnchor(null, true);
		}
	}

	// Token: 0x06000E5E RID: 3678 RVA: 0x0004B94C File Offset: 0x00049B4C
	public bool CanBeRaised(global::BasePlayer player)
	{
		return (!(player != null) || global::PlayerBoat.IsPlayerAuthedOnChildEntity(this, player, true)) && global::PlayerBoat.IsChildOfInteractablePlayerBoat(this) && !base.IsBusy() && this.Lowered;
	}

	// Token: 0x06000E5F RID: 3679 RVA: 0x0004B984 File Offset: 0x00049B84
	public bool CanBeLowered(global::BasePlayer player)
	{
		return (!(player != null) || global::PlayerBoat.IsPlayerAuthedOnChildEntity(this, player, true)) && global::PlayerBoat.IsChildOfInteractablePlayerBoat(this) && !base.IsBusy() && !this.Lowered && this.CanReachWater();
	}

	// Token: 0x06000E60 RID: 3680 RVA: 0x0004B9C4 File Offset: 0x00049BC4
	public bool CanReachWater()
	{
		return global::GamePhysics.LineOfSightRadius(this.AnchorTestPoint.position, this.AnchorTestPoint.position + -base.transform.up * this.RopeLength, 1218519041, this.AnchorRadius, null);
	}

	// Token: 0x06000E61 RID: 3681 RVA: 0x0004BA20 File Offset: 0x00049C20
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server]
	public void LowerAnchor(global::BaseEntity.RPCMessage msg)
	{
		this.LowerAnchor(msg.player, false);
	}

	// Token: 0x06000E62 RID: 3682 RVA: 0x0004BA30 File Offset: 0x00049C30
	public void LowerAnchor(global::BasePlayer player, bool instant = false)
	{
		if (!this.CanBeLowered(player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved12, true, false, true);
		this.WaitForLower(instant);
	}

	// Token: 0x06000E63 RID: 3683 RVA: 0x0004BA60 File Offset: 0x00049C60
	private void WaitForLower(bool instant)
	{
		if (instant)
		{
			this.OnFullyLowered();
			return;
		}
		base.CancelInvoke(new Action(this.OnFullyLowered));
		base.Invoke(new Action(this.OnFullyLowered), this.LowerDuration);
	}

	// Token: 0x06000E64 RID: 3684 RVA: 0x0004BA98 File Offset: 0x00049C98
	private void OnFullyLowered()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved12, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
		this.OnRaisedOrLowered();
	}

	// Token: 0x06000E65 RID: 3685 RVA: 0x0004BACC File Offset: 0x00049CCC
	private void RefreshAnchoring()
	{
		if (!this.Lowered || this.Lowering || this.Raising)
		{
			base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
	}

	// Token: 0x06000E66 RID: 3686 RVA: 0x0004BAFC File Offset: 0x00049CFC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	public void RaiseAnchor(global::BaseEntity.RPCMessage msg)
	{
		this.RaiseAnchor(msg.player);
	}

	// Token: 0x06000E67 RID: 3687 RVA: 0x0004BB0C File Offset: 0x00049D0C
	public void RaiseAnchor(global::BasePlayer player)
	{
		if (!this.CanBeRaised(player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved13, true, false, true);
		this.WaitForRaise();
	}

	// Token: 0x06000E68 RID: 3688 RVA: 0x0004BB3C File Offset: 0x00049D3C
	private void WaitForRaise()
	{
		base.CancelInvoke(new Action(this.OnFullyRaised));
		base.Invoke(new Action(this.OnFullyRaised), this.RaiseDuration);
	}

	// Token: 0x06000E69 RID: 3689 RVA: 0x0004BB68 File Offset: 0x00049D68
	private void OnFullyRaised()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved13, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		this.OnRaisedOrLowered();
	}

	// Token: 0x06000E6A RID: 3690 RVA: 0x0004BB9C File Offset: 0x00049D9C
	private void OnRaisedOrLowered()
	{
		this.RefreshAnchoring();
		global::BaseEntity baseEntity = this.parentEntity.Get(base.isServer);
		if (baseEntity.IsValid())
		{
			global::Anchor.IAnchorable anchorable = baseEntity as global::Anchor.IAnchorable;
			if (anchorable != null)
			{
				anchorable.OnAnchoredChanged();
			}
		}
	}

	// Token: 0x06000E6B RID: 3691 RVA: 0x0004BBDC File Offset: 0x00049DDC
	public override void Hurt(global::HitInfo info)
	{
		global::PlayerBoat parentPlayerBoat = global::PlayerBoat.GetParentPlayerBoat(this, false);
		if (parentPlayerBoat != null)
		{
			parentPlayerBoat.OnBoatDeployableHurt(this, info);
			return;
		}
		base.Hurt(info);
	}

	// Token: 0x06000E6C RID: 3692 RVA: 0x0004BC0C File Offset: 0x00049E0C
	void IBoatBuildingPiece.OnAddedToBoat(global::PlayerBoat boat)
	{
		if (!Rust.Application.isLoadingSave)
		{
			this.RaiseAnchor(null);
		}
	}

	// Token: 0x06000E6D RID: 3693 RVA: 0x0004BC1C File Offset: 0x00049E1C
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
	}

	// Token: 0x06000E6E RID: 3694 RVA: 0x0004BC28 File Offset: 0x00049E28
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return base.ShouldDisplayPickupOption(player) && !global::PlayerBoat.IsChildOfFinishedPlayerBoat(this);
	}

	// Token: 0x0400029A RID: 666
	[Header("Anchor")]
	public float RaiseDuration = 3f;

	// Token: 0x0400029B RID: 667
	public float LowerDuration = 3f;

	// Token: 0x0400029C RID: 668
	public float RopeLength = 1.5f;

	// Token: 0x0400029D RID: 669
	public float AnchorRadius = 0.5f;

	// Token: 0x0400029E RID: 670
	public Transform AnchorTestPoint;

	// Token: 0x0400029F RID: 671
	[Header("Visuals")]
	public Animator Animator;

	// Token: 0x040002A0 RID: 672
	public const global::BaseEntity.Flags Flag_Lowered = global::BaseEntity.Flags.Reserved3;

	// Token: 0x040002A1 RID: 673
	public const global::BaseEntity.Flags Flag_Lowering = global::BaseEntity.Flags.Reserved12;

	// Token: 0x040002A2 RID: 674
	public const global::BaseEntity.Flags Flag_Raising = global::BaseEntity.Flags.Reserved13;

	// Token: 0x040002A3 RID: 675
	public const global::BaseEntity.Flags Flag_Anchoring = global::BaseEntity.Flags.On;

	// Token: 0x02000078 RID: 120
	public interface IAnchorable
	{
		// Token: 0x06000E70 RID: 3696
		void OnAnchoredChanged();
	}
}
