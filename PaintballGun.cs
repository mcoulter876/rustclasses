using System;
using ConVar;
using Network;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200025E RID: 606
public class PaintballGun : global::BaseProjectile
{
	// Token: 0x060027A1 RID: 10145 RVA: 0x000FA5D8 File Offset: 0x000F87D8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PaintballGun.OnRpcMessage", 0))
		{
			if (rpc == 3661258788U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_PaintballColorChanged ");
				}
				using (TimeWarning.New("Server_PaintballColorChanged", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(3661258788U, "Server_PaintballColorChanged", this, player))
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
							this.Server_PaintballColorChanged(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_PaintballColorChanged", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060027A2 RID: 10146 RVA: 0x000FA784 File Offset: 0x000F8984
	public override int GetImpactEffectNumberValue(global::HitInfo hitInfo)
	{
		global::BasePlayer initiatorPlayer = hitInfo.InitiatorPlayer;
		if (initiatorPlayer == null)
		{
			return 0;
		}
		if (initiatorPlayer.isServer)
		{
			return initiatorPlayer.server_paintballColor;
		}
		return 0;
	}

	// Token: 0x060027A3 RID: 10147 RVA: 0x000FA7B4 File Offset: 0x000F89B4
	public override Rust.DamageType GetDamageTypeForEffect(global::HitInfo info)
	{
		return Rust.DamageType.Paintball;
	}

	// Token: 0x060027A4 RID: 10148 RVA: 0x000FA7B8 File Offset: 0x000F89B8
	public override global::Effect.Type GetEffectType(global::HitInfo info)
	{
		if (info.HitEntity.IsValid() && info.HitEntity.GetImpactEffect(info).isValid)
		{
			return base.GetEffectType(info);
		}
		return global::Effect.Type.PaintballSplat;
	}

	// Token: 0x060027A5 RID: 10149 RVA: 0x000FA7E4 File Offset: 0x000F89E4
	public override bool ForceSendMagazine(global::BaseNetworkable.SaveInfo saveInfo)
	{
		return true;
	}

	// Token: 0x060027A6 RID: 10150 RVA: 0x000FA7E8 File Offset: 0x000F89E8
	public override void DidAttackServerside()
	{
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060027A7 RID: 10151 RVA: 0x000FA7F4 File Offset: 0x000F89F4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void Server_PaintballColorChanged(global::BaseEntity.RPCMessage msg)
	{
		if (global::PaintballColorLookup.instance == null)
		{
			Debug.LogError("Failed to retrieve PaintballColorLookup instance");
			return;
		}
		int num = this.currentPaintballColor;
		int num2 = msg.read.Int32();
		if (num == num2)
		{
			return;
		}
		this.currentPaintballColor = Mathf.Clamp(num2, 0, global::PaintballColorLookup.instance.GetColorsCount() - 1);
		global::BasePlayer player = msg.player;
		player.server_paintballColor = num2;
		player.Server_SendPaintballColorUpdate(num2);
		if (this.primaryMagazine.contents > 0)
		{
			player.GiveItem(global::ItemManager.CreateByItemID(this.primaryMagazine.ammoType.itemid, this.primaryMagazine.contents, 0UL), global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
			base.SetAmmoCount(0);
		}
		base.SendNetworkUpdateImmediate();
		global::ItemManager.DoRemoves(false);
		player.inventory.ServerUpdate(0f);
	}

	// Token: 0x0400158F RID: 5519
	[Header("Paintball Gun")]
	public Renderer[] worldModelAmmoRenderers;

	// Token: 0x04001590 RID: 5520
	private static readonly int shaderProperty_Fill = Shader.PropertyToID("_Fill");

	// Token: 0x04001591 RID: 5521
	private static readonly int shaderProperty_Color = Shader.PropertyToID("_Color");

	// Token: 0x04001592 RID: 5522
	private static MaterialPropertyBlock ammoRendererBlock;

	// Token: 0x04001593 RID: 5523
	private int currentPaintballColor;

	// Token: 0x04001594 RID: 5524
	private int paintballColorPreReload;
}
