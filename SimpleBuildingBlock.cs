using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002AC RID: 684
public class SimpleBuildingBlock : global::StabilityEntity, global::ISimpleUpgradable, global::ISprayCallback
{
	// Token: 0x06002CEE RID: 11502 RVA: 0x0011CE38 File Offset: 0x0011B038
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SimpleBuildingBlock.OnRpcMessage", 0))
		{
			if (rpc == 2824056853U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DoSimpleUpgrade ");
				}
				using (TimeWarning.New("DoSimpleUpgrade", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2824056853U, "DoSimpleUpgrade", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2824056853U, "DoSimpleUpgrade", this, player, 3f))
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
							this.DoSimpleUpgrade(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in DoSimpleUpgrade", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002CEF RID: 11503 RVA: 0x0011D008 File Offset: 0x0011B208
	public override void InitShared()
	{
		base.InitShared();
		this.variants = global::PrefabAttribute.server.FindAll<global::SimpleBuildingBlockModelVariant>(this.prefabID);
	}

	// Token: 0x06002CF0 RID: 11504 RVA: 0x0011D028 File Offset: 0x0011B228
	public List<global::ItemDefinition> GetUpgradeItems()
	{
		return this.UpgradeItems;
	}

	// Token: 0x06002CF1 RID: 11505 RVA: 0x0011D030 File Offset: 0x0011B230
	public bool CanUpgrade(global::BasePlayer player, global::ItemDefinition upgradeItem)
	{
		return SimpleUpgrade.CanUpgrade(this, upgradeItem, player);
	}

	// Token: 0x06002CF2 RID: 11506 RVA: 0x0011D03C File Offset: 0x0011B23C
	public void DoUpgrade(global::BasePlayer player, global::ItemDefinition upgradeItem)
	{
		SimpleUpgrade.DoUpgrade(this, player, upgradeItem);
	}

	// Token: 0x06002CF3 RID: 11507 RVA: 0x0011D048 File Offset: 0x0011B248
	public global::BaseEntity.Menu.Option GetUpgradeMenuOption()
	{
		return this.UpgradeMenu;
	}

	// Token: 0x06002CF4 RID: 11508 RVA: 0x0011D050 File Offset: 0x0011B250
	public bool UpgradingEnabled()
	{
		return this.UpgradeItems != null && this.UpgradeItems.Count > 0;
	}

	// Token: 0x06002CF5 RID: 11509 RVA: 0x0011D06C File Offset: 0x0011B26C
	public bool CostIsItem()
	{
		return true;
	}

	// Token: 0x06002CF6 RID: 11510 RVA: 0x0011D070 File Offset: 0x0011B270
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void DoSimpleUpgrade(global::BaseEntity.RPCMessage msg)
	{
		if (base.SecondsSinceAttacked < 30f)
		{
			msg.player.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.CantUpgradeRecentlyDamaged, false, new string[]
			{
				(30f - base.SecondsSinceAttacked).ToString("N0")
			});
			return;
		}
		int num = msg.read.Int32();
		if (num < 0 || num >= this.UpgradeItems.Count)
		{
			return;
		}
		global::ItemDefinition upgradeItem = this.UpgradeItems[num];
		if (!this.CanUpgrade(msg.player, upgradeItem))
		{
			return;
		}
		this.DoUpgrade(msg.player, upgradeItem);
	}

	// Token: 0x06002CF7 RID: 11511 RVA: 0x0011D108 File Offset: 0x0011B308
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		this.PopulateVariants();
	}

	// Token: 0x06002CF8 RID: 11512 RVA: 0x0011D11C File Offset: 0x0011B31C
	private void PopulateVariants()
	{
		if (base.isServer && this.variants.Any<global::SimpleBuildingBlockModelVariant>())
		{
			ulong value = this.net.ID.Value;
			SeedRandom.Wanghash(ref value);
			SeedRandom.Wanghash(ref value);
			SeedRandom.Wanghash(ref value);
			int num = (int)(value % (ulong)((long)this.variants.Length));
			base.SetFlag(this.variants[num].Flag, true, false, true);
		}
	}

	// Token: 0x06002CF9 RID: 11513 RVA: 0x0011D18C File Offset: 0x0011B38C
	public void OnReskinned(global::BasePlayer byPlayer)
	{
		this.PopulateVariants();
	}

	// Token: 0x06002CFA RID: 11514 RVA: 0x0011D194 File Offset: 0x0011B394
	public void SetVariant(int index)
	{
		int num = index % this.variants.Length;
		foreach (global::SimpleBuildingBlockModelVariant simpleBuildingBlockModelVariant in this.variants)
		{
			base.SetFlag(simpleBuildingBlockModelVariant.Flag, false, false, false);
		}
		base.SetFlag(this.variants[num].Flag, true, false, true);
	}

	// Token: 0x06002CFB RID: 11515 RVA: 0x0011D1EC File Offset: 0x0011B3EC
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		if (base.isServer)
		{
			foreach (global::SimpleBuildingBlockModelVariant simpleBuildingBlockModelVariant in this.variants)
			{
				if (base.HasFlag(simpleBuildingBlockModelVariant.Flag))
				{
					base.SetFlag(simpleBuildingBlockModelVariant.Flag, false, false, true);
				}
			}
		}
	}

	// Token: 0x06002CFC RID: 11516 RVA: 0x0011D240 File Offset: 0x0011B440
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (this.variants != null)
		{
			this.RefreshVariant();
		}
	}

	// Token: 0x06002CFD RID: 11517 RVA: 0x0011D258 File Offset: 0x0011B458
	private void RefreshVariant()
	{
		if (this.variants == null)
		{
			return;
		}
		base.gameManager.Retire(this.currentModel);
		foreach (global::SimpleBuildingBlockModelVariant simpleBuildingBlockModelVariant in this.variants)
		{
			if (base.HasFlag(simpleBuildingBlockModelVariant.Flag))
			{
				GameObject gameObject = base.gameManager.CreatePrefab(simpleBuildingBlockModelVariant.prefab.resourcePath, base.transform, true, true);
				if (gameObject)
				{
					gameObject.transform.localPosition = simpleBuildingBlockModelVariant.localPosition;
					gameObject.transform.localRotation = simpleBuildingBlockModelVariant.localRotation;
				}
				this.currentModel = gameObject;
			}
		}
	}

	// Token: 0x06002CFE RID: 11518 RVA: 0x0011D2F8 File Offset: 0x0011B4F8
	public override void DestroyShared()
	{
		base.DestroyShared();
		base.gameManager.Retire(this.currentModel);
		this.currentModel = null;
	}

	// Token: 0x04001906 RID: 6406
	public List<global::ItemDefinition> UpgradeItems;

	// Token: 0x04001907 RID: 6407
	public global::BaseEntity.Menu.Option UpgradeMenu;

	// Token: 0x04001908 RID: 6408
	private GameObject currentModel;

	// Token: 0x04001909 RID: 6409
	private global::SimpleBuildingBlockModelVariant[] variants;
}
