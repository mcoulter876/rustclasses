using System;
using System.Collections.Generic;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001E6 RID: 486
public class Food : global::BaseMelee
{
	// Token: 0x0600216D RID: 8557 RVA: 0x000CFAE8 File Offset: 0x000CDCE8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Food.OnRpcMessage", 0))
		{
			if (rpc == 1921839088U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Consume ");
				}
				using (TimeWarning.New("Consume", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1921839088U, "Consume", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1921839088U, "Consume", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							this.Consume();
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Consume", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600216E RID: 8558 RVA: 0x000CFC40 File Offset: 0x000CDE40
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	public void Consume()
	{
		if (base.isServer)
		{
			if (base.HasAttackCooldown())
			{
				return;
			}
			base.StartAttackCooldown(this.repeatDelay / 2f);
		}
		global::Item item = this.GetItem();
		if (item == null)
		{
			return;
		}
		global::ItemModConsume component = item.info.GetComponent<global::ItemModConsume>();
		if (component == null)
		{
			return;
		}
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			return;
		}
		component.DoAction(item, ownerPlayer);
	}

	// Token: 0x040010E9 RID: 4329
	public global::FoodViewModel.FoodVisualConfig VisualConfig;

	// Token: 0x040010EA RID: 4330
	public List<GameObject> VisualRoots;
}
