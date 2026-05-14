using System;
using Network;
using UnityEngine;

// Token: 0x02000161 RID: 353
public class Boomerang : global::BaseMelee
{
	// Token: 0x06001B23 RID: 6947 RVA: 0x000A2834 File Offset: 0x000A0A34
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Boomerang.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000198 RID: 408
	// (get) Token: 0x06001B24 RID: 6948 RVA: 0x000A2874 File Offset: 0x000A0A74
	public bool HasThrown
	{
		get
		{
			return this.hasThrown;
		}
	}

	// Token: 0x06001B25 RID: 6949 RVA: 0x000A287C File Offset: 0x000A0A7C
	public override void SetHeld(bool bHeld)
	{
		base.SetHeld(bHeld);
		if (this.hasThrown)
		{
			global::Item ownerItem = base.GetOwnerItem();
			if (ownerItem != null)
			{
				ownerItem.UseItem(1);
				if (ownerItem.amount == 0)
				{
					ownerItem.SetParent(null);
				}
			}
		}
	}

	// Token: 0x06001B26 RID: 6950 RVA: 0x000A28B8 File Offset: 0x000A0AB8
	public void SetHasThrown(bool thrown)
	{
		this.hasThrown = thrown;
		base.ClientRPC(global::RpcTarget.NetworkGroup("RPC_Caught"), thrown);
	}

	// Token: 0x06001B27 RID: 6951 RVA: 0x000A28D4 File Offset: 0x000A0AD4
	public override void ServerUse(float damageModifier = 1f, float speedModifier = 1f, Matrix4x4? originOverride = null, bool useBulletThickness = true)
	{
		if (this.hasThrown)
		{
			return;
		}
		base.ServerUse(damageModifier, speedModifier, originOverride, useBulletThickness);
	}

	// Token: 0x06001B28 RID: 6952 RVA: 0x000A28EC File Offset: 0x000A0AEC
	protected override bool VerifyClientAttack(global::BasePlayer player)
	{
		return !this.hasThrown && base.VerifyClientAttack(player);
	}

	// Token: 0x06001B29 RID: 6953 RVA: 0x000A2900 File Offset: 0x000A0B00
	protected override void OnEntityThrow(global::BaseEntity ent)
	{
		base.OnEntityThrow(ent);
		this.SetHasThrown(true);
		global::ThrownBoomerang thrownBoomerang = ent as global::ThrownBoomerang;
		if (thrownBoomerang != null)
		{
			global::Item ownerItem = base.GetOwnerItem();
			if (ownerItem != null)
			{
				thrownBoomerang.Condition = ownerItem.condition;
			}
		}
	}

	// Token: 0x04000BD8 RID: 3032
	public static readonly int CatchHash = Animator.StringToHash("catch");

	// Token: 0x04000BD9 RID: 3033
	private static readonly int CaughtHash = Animator.StringToHash("caught");

	// Token: 0x04000BDA RID: 3034
	private bool hasThrown;
}
