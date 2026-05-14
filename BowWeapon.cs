using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000162 RID: 354
public class BowWeapon : global::BaseProjectile
{
	// Token: 0x06001B2C RID: 6956 RVA: 0x000A296C File Offset: 0x000A0B6C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BowWeapon.OnRpcMessage", 0))
		{
			if (rpc == 4228048190U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - BowReload ");
				}
				using (TimeWarning.New("BowReload", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(4228048190U, "BowReload", this, player))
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
							this.BowReload(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in BowReload", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000199 RID: 409
	// (get) Token: 0x06001B2D RID: 6957 RVA: 0x000A2B18 File Offset: 0x000A0D18
	private Action UpdateFireFlagAction
	{
		get
		{
			Action result;
			if ((result = this._updateFireFlagAction) == null)
			{
				result = (this._updateFireFlagAction = new Action(this.UpdateFireFlag));
			}
			return result;
		}
	}

	// Token: 0x06001B2E RID: 6958 RVA: 0x000A2B44 File Offset: 0x000A0D44
	public override void OnHeldChanged()
	{
		using (TimeWarning.New("BowWeapon.OnHeldChanged", 0))
		{
			base.OnHeldChanged();
			if (base.isServer)
			{
				if (base.IsDeployed())
				{
					base.InvokeRepeating(this.UpdateFireFlagAction, 0.1f, 0.1f);
				}
				else
				{
					base.CancelInvoke(this.UpdateFireFlagAction);
					if (base.IsOnFire())
					{
						base.SetFlag(global::BaseEntity.Flags.OnFire, false, false, true);
					}
				}
			}
		}
	}

	// Token: 0x06001B2F RID: 6959 RVA: 0x000A2BC8 File Offset: 0x000A0DC8
	private void UpdateFireFlag()
	{
		using (TimeWarning.New("BowWeapon.UpdateFireFlag", 0))
		{
			global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
			if (!ownerPlayer.IsUnityNull<global::BasePlayer>())
			{
				if (!base.IsOnFire() && ownerPlayer.modelState.aiming && this.primaryMagazine.ammoType == global::ArrowItemDefinitions.FireArrowItemDef)
				{
					base.SetFlag(global::BaseEntity.Flags.OnFire, true, false, true);
				}
				else if (base.IsOnFire() && (!ownerPlayer.modelState.aiming || this.primaryMagazine.ammoType != global::ArrowItemDefinitions.FireArrowItemDef))
				{
					base.SetFlag(global::BaseEntity.Flags.OnFire, false, false, true);
				}
			}
			else
			{
				base.SetFlag(global::BaseEntity.Flags.OnFire, false, false, true);
			}
			if (base.IsOnFire())
			{
				SingletonComponent<global::NpcFireManager>.Instance.Move(this);
			}
		}
	}

	// Token: 0x06001B30 RID: 6960 RVA: 0x000A2C9C File Offset: 0x000A0E9C
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server]
	private void BowReload(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer != null)
		{
			this.TryReloadMagazine(ownerPlayer.inventory, -1);
		}
	}

	// Token: 0x06001B31 RID: 6961 RVA: 0x000A2CC8 File Offset: 0x000A0EC8
	public override bool ForceSendMagazine(global::BaseNetworkable.SaveInfo saveInfo)
	{
		return true;
	}

	// Token: 0x04000BDB RID: 3035
	private Action _updateFireFlagAction;
}
