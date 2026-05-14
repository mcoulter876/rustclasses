using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002E0 RID: 736
public class TorchDeployableLightSource : global::StorageContainer, global::ISplashable, global::IIgniteable, global::IAlwaysOn
{
	// Token: 0x06002F7F RID: 12159 RVA: 0x0012F9D8 File Offset: 0x0012DBD8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("TorchDeployableLightSource.OnRpcMessage", 0))
		{
			if (rpc == 3305620958U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestTurnOnOff ");
				}
				using (TimeWarning.New("RequestTurnOnOff", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3305620958U, "RequestTurnOnOff", this, player, 3f))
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
							this.RequestTurnOnOff(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RequestTurnOnOff", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002F80 RID: 12160 RVA: 0x0012FB8C File Offset: 0x0012DD8C
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		global::ItemDefinition[] allowedTorches = this.AllowedTorches;
		for (int i = 0; i < allowedTorches.Length; i++)
		{
			if (allowedTorches[i] == item.info)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002F81 RID: 12161 RVA: 0x0012FBC4 File Offset: 0x0012DDC4
	private bool ShouldUseBuiltInFx(global::ItemDefinition def)
	{
		if (def == null)
		{
			return false;
		}
		global::ItemDefinition[] builtInFxItems = this.BuiltInFxItems;
		for (int i = 0; i < builtInFxItems.Length; i++)
		{
			if (builtInFxItems[i] == def)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002F82 RID: 12162 RVA: 0x0012FC00 File Offset: 0x0012DE00
	private void UpdateTorch()
	{
		global::Item item = this.CurrentTorch;
		if (item != null && item.isBroken)
		{
			item = null;
		}
		global::ItemDefinition itemDefinition = (item != null) ? item.info : null;
		if (itemDefinition != this.spawnedTorchDef)
		{
			this.spawnedTorchDef = itemDefinition;
			base.SetFlag(global::BaseEntity.Flags.Reserved2, this.ShouldUseBuiltInFx(itemDefinition), false, false);
			global::TorchWeapon torchWeapon = this.spawnedTorch.Get(true);
			if (torchWeapon != null)
			{
				torchWeapon.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			this.spawnedTorch.Set(null);
			if (itemDefinition != null)
			{
				global::TorchWeapon component = global::GameManager.server.CreateEntity(itemDefinition.GetComponent<global::ItemModEntity>().entityPrefab.resourcePath, this.TorchRoot.position, this.TorchRoot.rotation, true).GetComponent<global::TorchWeapon>();
				component.SetParent(this, true, false);
				component.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
				component.Spawn();
				this.spawnedTorch.Set(component);
			}
			else
			{
				base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
			}
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved1, this.spawnedTorch.Get(true) != null, false, true);
		if (!base.HasFlag(global::BaseEntity.Flags.Reserved1) && base.IsInvoking(new Action(this.TickTorchDurability)))
		{
			base.CancelInvoke(new Action(this.TickTorchDurability));
		}
	}

	// Token: 0x06002F83 RID: 12163 RVA: 0x0012FD4C File Offset: 0x0012DF4C
	private void TickTorchDurability()
	{
		global::Item currentTorch = this.CurrentTorch;
		if (currentTorch != null && !this.IsAlwaysOn())
		{
			currentTorch.LoseCondition(0.083333336f);
		}
	}

	// Token: 0x06002F84 RID: 12164 RVA: 0x0012FD78 File Offset: 0x0012DF78
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		foreach (global::BaseEntity baseEntity in this.children)
		{
			global::TorchWeapon torchWeapon = baseEntity as global::TorchWeapon;
			if (torchWeapon != null)
			{
				this.spawnedTorch.Set(torchWeapon);
				torchWeapon.SetFlag(global::BaseEntity.Flags.On, base.IsOn(), false, true);
				break;
			}
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved1) && base.IsOn())
		{
			base.InvokeRepeating(new Action(this.TickTorchDurability), 1f, 1f);
		}
	}

	// Token: 0x06002F85 RID: 12165 RVA: 0x0012FE20 File Offset: 0x0012E020
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		this.UpdateTorch();
	}

	// Token: 0x17000353 RID: 851
	// (get) Token: 0x06002F86 RID: 12166 RVA: 0x0012FE30 File Offset: 0x0012E030
	private global::Item CurrentTorch
	{
		get
		{
			return base.inventory.GetSlot(0);
		}
	}

	// Token: 0x06002F87 RID: 12167 RVA: 0x0012FE40 File Offset: 0x0012E040
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void RequestTurnOnOff(global::BaseEntity.RPCMessage msg)
	{
		bool wantsOn = msg.read.Bit();
		this.TryToggle(wantsOn);
	}

	// Token: 0x06002F88 RID: 12168 RVA: 0x0012FE60 File Offset: 0x0012E060
	private void TryToggle(bool wantsOn)
	{
		if (this.CurrentTorch == null)
		{
			return;
		}
		global::TorchWeapon torchWeapon = this.spawnedTorch.Get(true);
		if (torchWeapon == null)
		{
			return;
		}
		torchWeapon.SetFlag(global::BaseEntity.Flags.On, wantsOn, false, true);
		base.SetFlag(global::BaseEntity.Flags.On, wantsOn, false, true);
		if (base.HasFlag(global::BaseEntity.Flags.Reserved1) && wantsOn)
		{
			base.InvokeRepeating(new Action(this.TickTorchDurability), 1f, 1f);
			return;
		}
		base.CancelInvoke(new Action(this.TickTorchDurability));
	}

	// Token: 0x06002F89 RID: 12169 RVA: 0x0012FEE0 File Offset: 0x0012E0E0
	public bool WantsSplash(global::ItemDefinition splashType, int amount)
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved1) && base.IsOn();
	}

	// Token: 0x06002F8A RID: 12170 RVA: 0x0012FEF8 File Offset: 0x0012E0F8
	public int DoSplash(global::ItemDefinition splashType, int amount)
	{
		this.TryToggle(false);
		return 10;
	}

	// Token: 0x06002F8B RID: 12171 RVA: 0x0012FF04 File Offset: 0x0012E104
	public void Ignite(Vector3 fromPos)
	{
		this.TryToggle(true);
	}

	// Token: 0x06002F8C RID: 12172 RVA: 0x0012FF10 File Offset: 0x0012E110
	public bool CanIgnite()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved1) && !base.IsOn();
	}

	// Token: 0x06002F8D RID: 12173 RVA: 0x0012FF2C File Offset: 0x0012E12C
	public virtual bool IsAlwaysOn()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved3) && ConVar.Creative.alwaysOnEnabled;
	}

	// Token: 0x06002F8E RID: 12174 RVA: 0x0012FF44 File Offset: 0x0012E144
	public override void ServerInit()
	{
		base.ServerInit();
		global::SplashableStaticGrid.RegisterSplashable(this);
	}

	// Token: 0x06002F8F RID: 12175 RVA: 0x0012FF54 File Offset: 0x0012E154
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::SplashableStaticGrid.DeregisterSplashable(this);
	}

	// Token: 0x06002F90 RID: 12176 RVA: 0x0012FF64 File Offset: 0x0012E164
	public void SetAlwaysOn(bool flag)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved3, flag, false, true);
		this.AlwaysOnToggled(flag);
	}

	// Token: 0x06002F91 RID: 12177 RVA: 0x0012FF7C File Offset: 0x0012E17C
	public void AlwaysOnToggled(bool flag)
	{
		if (flag)
		{
			if (this.AllowedTorches == null || this.AllowedTorches.Length == 0 || base.inventory == null)
			{
				return;
			}
			if (!base.HasFlag(global::BaseEntity.Flags.Reserved1))
			{
				global::ItemDefinition itemDefinition = this.AllowedTorches[0];
				if (itemDefinition == null)
				{
					return;
				}
				global::ItemManager.Create(itemDefinition, 1, 0UL, true).MoveToContainer(base.inventory, 0, false, false, null, true);
			}
		}
		this.TryToggle(flag);
	}

	// Token: 0x04001AF7 RID: 6903
	public global::ItemDefinition[] AllowedTorches;

	// Token: 0x04001AF8 RID: 6904
	public Transform TorchRoot;

	// Token: 0x04001AF9 RID: 6905
	public const global::BaseEntity.Flags HasTorch = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04001AFA RID: 6906
	public const global::BaseEntity.Flags UseBuiltInFx = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04001AFB RID: 6907
	public const global::BaseEntity.Flags AlwaysOn = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04001AFC RID: 6908
	public global::ItemDefinition[] BuiltInFxItems = new global::ItemDefinition[0];

	// Token: 0x04001AFD RID: 6909
	private global::EntityRef<global::TorchWeapon> spawnedTorch;

	// Token: 0x04001AFE RID: 6910
	private global::ItemDefinition spawnedTorchDef;
}
