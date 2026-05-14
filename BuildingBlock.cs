using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000168 RID: 360
public class BuildingBlock : global::StabilityEntity
{
	// Token: 0x06001BA8 RID: 7080 RVA: 0x000A72D0 File Offset: 0x000A54D0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BuildingBlock.OnRpcMessage", 0))
		{
			if (rpc == 1956645865U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DoRotation ");
				}
				using (TimeWarning.New("DoRotation", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1956645865U, "DoRotation", this, player, 3f, false))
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
							this.DoRotation(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in DoRotation", true);
					}
				}
				return true;
			}
			if (rpc == 3746288057U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DoUpgradeToGrade ");
				}
				using (TimeWarning.New("DoUpgradeToGrade", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3746288057U, "DoUpgradeToGrade", this, player, 3f, false))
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
							this.DoUpgradeToGrade(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in DoUpgradeToGrade", true);
					}
				}
				return true;
			}
			if (rpc == 526349102U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_PickupWallpaperStart ");
				}
				using (TimeWarning.New("RPC_PickupWallpaperStart", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(526349102U, "RPC_PickupWallpaperStart", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_PickupWallpaperStart(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_PickupWallpaperStart", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700019F RID: 415
	// (get) Token: 0x06001BA9 RID: 7081 RVA: 0x000A7754 File Offset: 0x000A5954
	public override bool IsDemolishSupported
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001BAA RID: 7082 RVA: 0x000A7758 File Offset: 0x000A5958
	public override void ResetState()
	{
		base.ResetState();
		this.blockDefinition = null;
		this.forceSkinRefresh = false;
		this.modelState = 0UL;
		this.lastModelState = 0UL;
		this.wallpaperID = 0UL;
		this.wallpaperID2 = 0UL;
		this.wallpaperHealth = -1f;
		this.wallpaperHealth2 = -1f;
		this.wallpaperRotation = 0f;
		this.wallpaperRotation2 = 0f;
		this.grade = global::BuildingGrade.Enum.Twigs;
		this.lastGrade = global::BuildingGrade.Enum.None;
		this.DestroySkin();
		this.UpdatePlaceholder(true);
	}

	// Token: 0x06001BAB RID: 7083 RVA: 0x000A77E0 File Offset: 0x000A59E0
	public override void InitShared()
	{
		base.InitShared();
		this.placeholderRenderer = base.GetComponent<MeshRenderer>();
		this.placeholderCollider = base.GetComponent<MeshCollider>();
	}

	// Token: 0x06001BAC RID: 7084 RVA: 0x000A7800 File Offset: 0x000A5A00
	public override void PostInitShared()
	{
		this.baseProtection = this.currentGrade.gradeBase.damageProtecton;
		this.grade = this.currentGrade.gradeBase.type;
		base.PostInitShared();
	}

	// Token: 0x06001BAD RID: 7085 RVA: 0x000A7834 File Offset: 0x000A5A34
	public override void DestroyShared()
	{
		if (base.isServer)
		{
			this.RefreshNeighbours(false);
		}
		base.DestroyShared();
	}

	// Token: 0x06001BAE RID: 7086 RVA: 0x000A784C File Offset: 0x000A5A4C
	public override string Categorize()
	{
		return "building";
	}

	// Token: 0x06001BAF RID: 7087 RVA: 0x000A7854 File Offset: 0x000A5A54
	public override float AntiHackPadding()
	{
		return 1f;
	}

	// Token: 0x06001BB0 RID: 7088 RVA: 0x000A785C File Offset: 0x000A5A5C
	public override bool IsOutside()
	{
		float outside_test_range = ConVar.Decay.outside_test_range;
		Vector3 a = base.PivotPoint();
		for (int i = 0; i < global::BuildingBlock.outsideLookupOffsets.Length; i++)
		{
			Vector3 a2 = global::BuildingBlock.outsideLookupOffsets[i];
			Vector3 origin = a + a2 * outside_test_range;
			if (!UnityEngine.Physics.Raycast(new Ray(origin, -a2), outside_test_range - 0.5f, 2097152))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001BB1 RID: 7089 RVA: 0x000A78C8 File Offset: 0x000A5AC8
	public virtual bool Interactable()
	{
		return true;
	}

	// Token: 0x06001BB2 RID: 7090 RVA: 0x000A78CC File Offset: 0x000A5ACC
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x06001BB3 RID: 7091 RVA: 0x000A78D0 File Offset: 0x000A5AD0
	public override bool CanReturnEmptyBuildingPrivilege()
	{
		return true;
	}

	// Token: 0x170001A0 RID: 416
	// (get) Token: 0x06001BB4 RID: 7092 RVA: 0x000A78D4 File Offset: 0x000A5AD4
	// (set) Token: 0x06001BB5 RID: 7093 RVA: 0x000A78DC File Offset: 0x000A5ADC
	public ulong modelState { get; set; }

	// Token: 0x170001A1 RID: 417
	// (get) Token: 0x06001BB6 RID: 7094 RVA: 0x000A78E8 File Offset: 0x000A5AE8
	// (set) Token: 0x06001BB7 RID: 7095 RVA: 0x000A78F0 File Offset: 0x000A5AF0
	public uint customColour { get; private set; }

	// Token: 0x06001BB8 RID: 7096 RVA: 0x000A78FC File Offset: 0x000A5AFC
	public void SetConditionalModel(ulong state)
	{
		if (state != this.modelState)
		{
			this.modelState = state;
			if (base.isServer)
			{
				global::GlobalNetworkHandler server = global::GlobalNetworkHandler.server;
				if (server == null)
				{
					return;
				}
				server.TrySendNetworkUpdate(this);
			}
		}
	}

	// Token: 0x06001BB9 RID: 7097 RVA: 0x000A7928 File Offset: 0x000A5B28
	public bool GetConditionalModel(int index)
	{
		return (this.modelState & 1UL << index) > 0UL;
	}

	// Token: 0x170001A2 RID: 418
	// (get) Token: 0x06001BBA RID: 7098 RVA: 0x000A793C File Offset: 0x000A5B3C
	public global::ConstructionGrade currentGrade
	{
		get
		{
			if (this.blockDefinition == null)
			{
				Debug.LogWarning(string.Format("blockDefinition is null for {0} {1} {2}", base.ShortPrefabName, this.grade, this.skinID));
				return null;
			}
			global::ConstructionGrade constructionGrade = this.blockDefinition.GetGrade(this.grade, this.skinID);
			if (constructionGrade == null)
			{
				Debug.LogWarning(string.Format("currentGrade is null for {0} {1} {2}", base.ShortPrefabName, this.grade, this.skinID));
				return null;
			}
			return constructionGrade;
		}
	}

	// Token: 0x06001BBB RID: 7099 RVA: 0x000A79D4 File Offset: 0x000A5BD4
	public bool CanChangeToGrade(global::BuildingGrade.Enum iGrade, ulong iSkin, global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanChangeGrade", player, this, iGrade, iSkin);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return (player.IsInCreativeMode && ConVar.Creative.freeBuild) || (this.HasUpgradePrivilege(iGrade, iSkin, player) && !this.IsUpgradeBlocked());
	}

	// Token: 0x06001BBC RID: 7100 RVA: 0x000A7A34 File Offset: 0x000A5C34
	public bool HasUpgradePrivilege(global::BuildingGrade.Enum iGrade, ulong iSkin, global::BasePlayer player)
	{
		return (player.IsInCreativeMode && ConVar.Creative.freeBuild) || (iGrade >= this.grade && (iGrade != this.grade || iSkin != this.skinID) && iGrade > global::BuildingGrade.Enum.None && iGrade < global::BuildingGrade.Enum.Count && !player.IsBuildingBlocked(base.transform.position, base.transform.rotation, this.bounds));
	}

	// Token: 0x06001BBD RID: 7101 RVA: 0x000A7AA4 File Offset: 0x000A5CA4
	public bool IsUpgradeBlocked()
	{
		if (!this.blockDefinition.checkVolumeOnUpgrade)
		{
			return false;
		}
		global::DeployVolume[] volumes = global::PrefabAttribute.server.FindAll<global::DeployVolume>(this.prefabID);
		return global::DeployVolume.Check(base.transform.position, base.transform.rotation, volumes, ~(1 << base.gameObject.layer));
	}

	// Token: 0x06001BBE RID: 7102 RVA: 0x000A7B00 File Offset: 0x000A5D00
	public bool CanAffordUpgrade(global::BuildingGrade.Enum iGrade, ulong iSkin, global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanAffordUpgrade", player, this, iGrade, iSkin);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (player != null && player.IsInCreativeMode && ConVar.Creative.freeBuild)
		{
			return true;
		}
		if (!ConVar.Decay.CanUpgradeToGrade(iGrade))
		{
			return false;
		}
		foreach (global::ItemAmount itemAmount in this.blockDefinition.GetGrade(iGrade, iSkin).CostToBuild(this.grade))
		{
			if ((float)player.inventory.GetAmount(itemAmount.itemid, false) < itemAmount.amount)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001BBF RID: 7103 RVA: 0x000A7BD0 File Offset: 0x000A5DD0
	public void SetGrade(global::BuildingGrade.Enum iGrade)
	{
		if (this.blockDefinition.grades == null || iGrade <= global::BuildingGrade.Enum.None || iGrade >= global::BuildingGrade.Enum.Count)
		{
			Debug.LogError("Tried to set to undefined grade! " + this.blockDefinition.fullName, base.gameObject);
			return;
		}
		this.grade = iGrade;
		this.grade = this.currentGrade.gradeBase.type;
		this.UpdateGrade();
	}

	// Token: 0x06001BC0 RID: 7104 RVA: 0x000A7C38 File Offset: 0x000A5E38
	public void UpdateGrade()
	{
		this.baseProtection = this.currentGrade.gradeBase.damageProtecton;
	}

	// Token: 0x06001BC1 RID: 7105 RVA: 0x000A7C50 File Offset: 0x000A5E50
	protected override void OnSkinChanged(ulong oldSkinID, ulong newSkinID)
	{
		if (oldSkinID == newSkinID)
		{
			return;
		}
		this.skinID = newSkinID;
	}

	// Token: 0x06001BC2 RID: 7106 RVA: 0x000A7C60 File Offset: 0x000A5E60
	protected override void OnSkinPreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
	}

	// Token: 0x06001BC3 RID: 7107 RVA: 0x000A7C64 File Offset: 0x000A5E64
	public void SetHealthToMax()
	{
		base.health = this.MaxHealth();
	}

	// Token: 0x06001BC4 RID: 7108 RVA: 0x000A7C74 File Offset: 0x000A5E74
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void DoUpgradeToGrade(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		global::ConstructionGrade constructionGrade = this.blockDefinition.GetGrade((global::BuildingGrade.Enum)msg.read.Int32(), msg.read.UInt64());
		if (constructionGrade == null)
		{
			return;
		}
		if (!this.CanChangeToGrade(constructionGrade.gradeBase.type, constructionGrade.gradeBase.skin, msg.player))
		{
			if (global::DeployVolume.LastDeployHit != null)
			{
				global::BaseEntity baseEntity = global::DeployVolume.LastDeployHit.ToBaseEntity(false);
				if (baseEntity != null)
				{
					global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
					if (basePlayer != null)
					{
						ulong currentTeam = msg.player.currentTeam;
						if (currentTeam != 0UL && currentTeam == basePlayer.currentTeam)
						{
							string playerNameStreamSafe = global::NameHelper.GetPlayerNameStreamSafe(msg.player, basePlayer);
							msg.player.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.BlockedByPlayer, false, new string[]
							{
								playerNameStreamSafe
							});
						}
					}
				}
			}
			return;
		}
		if (Interface.CallHook("OnStructureUpgrade", this, msg.player, constructionGrade.gradeBase.type, constructionGrade.gradeBase.skin) != null)
		{
			return;
		}
		if (!this.CanAffordUpgrade(constructionGrade.gradeBase.type, constructionGrade.gradeBase.skin, msg.player))
		{
			return;
		}
		if (base.SecondsSinceAttacked < 30f)
		{
			msg.player.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.CantUpgradeRecentlyDamaged, false, new string[]
			{
				(30f - base.SecondsSinceAttacked).ToString("N0")
			});
			return;
		}
		if (!constructionGrade.gradeBase.alwaysUnlock && constructionGrade.gradeBase.skin != 0UL && !msg.player.blueprints.steamInventory.HasItem((int)constructionGrade.gradeBase.skin))
		{
			msg.player.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.SkinNotOwned, false, Array.Empty<string>());
			return;
		}
		this.PayForUpgrade(constructionGrade, msg.player);
		if (msg.player != null)
		{
			this.playerCustomColourToApply = this.GetShippingContainerBlockColourForPlayer(msg.player);
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("DoUpgradeEffect"), (int)constructionGrade.gradeBase.type, constructionGrade.gradeBase.skin);
		global::BuildingGrade.Enum @enum = this.grade;
		Facepunch.Rust.Analytics.Azure.OnBuildingBlockUpgraded(msg.player, this, constructionGrade.gradeBase.type, this.playerCustomColourToApply, constructionGrade.gradeBase.skin);
		this.OnSkinChanged(this.skinID, constructionGrade.gradeBase.skin);
		this.ChangeGrade(constructionGrade.gradeBase.type, true, true);
		if (msg.player != null && @enum != constructionGrade.gradeBase.type)
		{
			msg.player.ProcessMissionEvent(global::BaseMission.MissionEventType.UPGRADE_BUILDING_GRADE, new global::BaseMission.MissionEventPayload
			{
				NetworkIdentifier = this.net.ID,
				IntIdentifier = (int)constructionGrade.gradeBase.type
			}, 1f);
		}
		Interface.CallHook("OnStructureUpgraded", this, msg.player, constructionGrade.gradeBase.type, constructionGrade.gradeBase.skin);
		this.timePlaced = this.GetNetworkTime();
	}

	// Token: 0x06001BC5 RID: 7109 RVA: 0x000A7F90 File Offset: 0x000A6190
	private uint GetShippingContainerBlockColourForPlayer(global::BasePlayer player)
	{
		if (player == null)
		{
			return 0U;
		}
		int infoInt = player.GetInfoInt("client.SelectedShippingContainerBlockColour", 0);
		if (infoInt >= 0)
		{
			return (uint)infoInt;
		}
		return 0U;
	}

	// Token: 0x06001BC6 RID: 7110 RVA: 0x000A7FBC File Offset: 0x000A61BC
	public void ChangeGradeAndSkin(global::BuildingGrade.Enum targetGrade, ulong skin, bool playEffect = false, bool updateSkin = true)
	{
		this.OnSkinChanged(this.skinID, skin);
		this.ChangeGrade(targetGrade, playEffect, updateSkin);
	}

	// Token: 0x06001BC7 RID: 7111 RVA: 0x000A7FD8 File Offset: 0x000A61D8
	public void ChangeGrade(global::BuildingGrade.Enum targetGrade, bool playEffect = false, bool updateSkin = true)
	{
		this.SetGrade(targetGrade);
		if (this.grade != this.lastGrade)
		{
			this.SetHealthToMax();
			this.StartBeingRotatable();
		}
		if (updateSkin)
		{
			this.UpdateSkin(false);
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		base.ResetUpkeepTime();
		base.UpdateSurroundingEntities();
		global::GlobalNetworkHandler.server.TrySendNetworkUpdate(this);
		global::BuildingManager.Building building = global::BuildingManager.server.GetBuilding(this.buildingID);
		if (building != null)
		{
			building.Dirty();
		}
	}

	// Token: 0x06001BC8 RID: 7112 RVA: 0x000A804C File Offset: 0x000A624C
	public void PayForUpgrade(global::ConstructionGrade g, global::BasePlayer player)
	{
		if (Interface.CallHook("OnPayForUpgrade", player, this, g) != null)
		{
			return;
		}
		if (player.IsInCreativeMode && ConVar.Creative.freeBuild)
		{
			return;
		}
		List<global::Item> list = new List<global::Item>();
		foreach (global::ItemAmount itemAmount in g.CostToBuild(this.grade))
		{
			player.inventory.Take(list, itemAmount.itemid, (int)itemAmount.amount);
			global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(itemAmount.itemid);
			Facepunch.Rust.Analytics.Azure.LogResource(Facepunch.Rust.Analytics.Azure.ResourceMode.Consumed, "upgrade_block", itemDefinition.shortname, (int)itemAmount.amount, this, null, false, null, player.userID, null, null, null, 0UL);
			player.Command("note.inv " + itemAmount.itemid.ToString() + " " + (itemAmount.amount * -1f).ToString(), Array.Empty<object>());
		}
		foreach (global::Item item in list)
		{
			item.Remove(0f);
		}
	}

	// Token: 0x06001BC9 RID: 7113 RVA: 0x000A819C File Offset: 0x000A639C
	public void SetCustomColour(uint newColour)
	{
		if (newColour == this.customColour)
		{
			return;
		}
		this.customColour = newColour;
		base.SendNetworkUpdateImmediate();
		base.ClientRPC(global::RpcTarget.NetworkGroup("RefreshSkin"));
		global::GlobalNetworkHandler.server.TrySendNetworkUpdate(this);
	}

	// Token: 0x06001BCA RID: 7114 RVA: 0x000A81D0 File Offset: 0x000A63D0
	public bool NeedsSkinChange()
	{
		return this.currentSkin == null || this.forceSkinRefresh || this.lastGrade != this.grade || this.lastModelState != this.modelState || this.lastSkinID != this.skinID;
	}

	// Token: 0x06001BCB RID: 7115 RVA: 0x000A8224 File Offset: 0x000A6424
	public void UpdateSkin(bool force = false)
	{
		if (force)
		{
			this.forceSkinRefresh = true;
		}
		if (!this.NeedsSkinChange())
		{
			return;
		}
		if (this.cachedStability <= 0f || base.isServer)
		{
			this.ChangeSkin();
			return;
		}
		if (!this.skinChange)
		{
			this.skinChange = new global::DeferredAction(this, new Action(this.ChangeSkin), global::ActionPriority.Medium);
		}
		if (!this.skinChange.Idle)
		{
			return;
		}
		this.skinChange.Invoke();
	}

	// Token: 0x06001BCC RID: 7116 RVA: 0x000A82A0 File Offset: 0x000A64A0
	private void DestroySkin()
	{
		if (this.currentSkin != null)
		{
			this.currentSkin.Destroy(this);
			this.currentSkin = null;
		}
	}

	// Token: 0x06001BCD RID: 7117 RVA: 0x000A82C4 File Offset: 0x000A64C4
	public void RefreshNeighbours(bool linkToNeighbours)
	{
		List<global::EntityLink> entityLinks = base.GetEntityLinks(linkToNeighbours);
		for (int i = 0; i < entityLinks.Count; i++)
		{
			global::EntityLink entityLink = entityLinks[i];
			for (int j = 0; j < entityLink.connections.Count; j++)
			{
				global::BuildingBlock buildingBlock = entityLink.connections[j].owner as global::BuildingBlock;
				if (!(buildingBlock == null))
				{
					if (Rust.Application.isLoading)
					{
						buildingBlock.UpdateSkin(true);
					}
					else
					{
						global::BuildingBlock.updateSkinQueueServer.Add(buildingBlock);
					}
				}
			}
		}
	}

	// Token: 0x06001BCE RID: 7118 RVA: 0x000A8348 File Offset: 0x000A6548
	private void UpdatePlaceholder(bool state)
	{
		if (this.placeholderRenderer)
		{
			this.placeholderRenderer.enabled = state;
		}
		if (this.placeholderCollider)
		{
			this.placeholderCollider.enabled = state;
		}
	}

	// Token: 0x06001BCF RID: 7119 RVA: 0x000A837C File Offset: 0x000A657C
	protected void ChangeSkin()
	{
		if (base.IsDestroyed)
		{
			return;
		}
		global::ConstructionGrade currentGrade = this.currentGrade;
		if (this.currentGrade == null)
		{
			Debug.LogWarning("CurrentGrade is null!");
			return;
		}
		if (currentGrade.skinObject.isValid)
		{
			this.ChangeSkin(currentGrade.skinObject);
			return;
		}
		global::ConstructionGrade defaultGrade = this.blockDefinition.defaultGrade;
		if (defaultGrade.skinObject.isValid)
		{
			this.ChangeSkin(defaultGrade.skinObject);
			return;
		}
		string str = "No skins found for ";
		GameObject gameObject = base.gameObject;
		Debug.LogWarning(str + ((gameObject != null) ? gameObject.ToString() : null));
	}

	// Token: 0x06001BD0 RID: 7120 RVA: 0x000A8414 File Offset: 0x000A6614
	public void ChangeSkin(global::GameObjectRef prefab)
	{
		bool flag = this.lastGrade != this.grade || this.lastSkinID != this.skinID;
		this.lastGrade = this.grade;
		this.lastSkinID = this.skinID;
		if (flag)
		{
			if (this.currentSkin == null)
			{
				this.UpdatePlaceholder(false);
			}
			else
			{
				this.DestroySkin();
			}
			GameObject gameObject = base.gameManager.CreatePrefab(prefab.resourcePath, base.transform, true, true);
			this.currentSkin = gameObject.GetComponent<global::ConstructionSkin>();
			if (this.currentSkin != null && base.isServer && !Rust.Application.isLoading)
			{
				this.customColour = this.currentSkin.GetStartingDetailColour(this.playerCustomColourToApply);
			}
			global::Model component = this.currentSkin.GetComponent<global::Model>();
			base.SetModel(component);
			Assert.IsTrue(this.model == component, "Didn't manage to set model successfully!");
		}
		if (base.isServer)
		{
			this.SetConditionalModel(this.currentSkin.DetermineConditionalModelState(this));
		}
		bool flag2 = this.lastModelState != this.modelState;
		this.lastModelState = this.modelState;
		bool flag3 = this.lastCustomColour != this.customColour;
		this.lastCustomColour = this.customColour;
		if (flag || flag2 || this.forceSkinRefresh || flag3)
		{
			this.currentSkin.Refresh(this);
			if (base.isServer && flag2)
			{
				this.CheckForPipes();
			}
			this.forceSkinRefresh = false;
		}
		if (base.isServer)
		{
			if (flag)
			{
				this.RefreshNeighbours(true);
			}
			if (flag2)
			{
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
			this.timePlaced = this.GetNetworkTime();
		}
	}

	// Token: 0x06001BD1 RID: 7121 RVA: 0x000A85B8 File Offset: 0x000A67B8
	public override bool ShouldBlockProjectiles()
	{
		return this.grade > global::BuildingGrade.Enum.Twigs;
	}

	// Token: 0x06001BD2 RID: 7122 RVA: 0x000A85C4 File Offset: 0x000A67C4
	[ContextMenu("Check for pipes")]
	public void CheckForPipes()
	{
		if (!this.CheckForPipesOnModelChange || !ConVar.Server.enforcePipeChecksOnBuildingBlockChanges || Rust.Application.isLoading)
		{
			return;
		}
		List<global::ColliderInfo_Pipe> list = Facepunch.Pool.Get<List<global::ColliderInfo_Pipe>>();
		Bounds bounds = this.bounds;
		bounds.extents *= 0.97f;
		global::Vis.Components<global::ColliderInfo_Pipe>((this.AlternativePipeBounds != null) ? this.AlternativePipeBounds.GetObb() : new OBB(base.transform, bounds), list, 536870912, QueryTriggerInteraction.Collide);
		foreach (global::ColliderInfo_Pipe colliderInfo_Pipe in list)
		{
			if (!(colliderInfo_Pipe == null) && colliderInfo_Pipe.gameObject.activeInHierarchy && colliderInfo_Pipe.HasFlag(global::ColliderInfo.Flags.OnlyBlockBuildingBlock) && colliderInfo_Pipe.ParentEntity != null && colliderInfo_Pipe.ParentEntity.isServer)
			{
				global::WireTool.AttemptClearSlot(colliderInfo_Pipe.ParentEntity, null, colliderInfo_Pipe.OutputSlotIndex, false);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::ColliderInfo_Pipe>(ref list);
	}

	// Token: 0x06001BD3 RID: 7123 RVA: 0x000A86D0 File Offset: 0x000A68D0
	private void OnHammered()
	{
	}

	// Token: 0x06001BD4 RID: 7124 RVA: 0x000A86D4 File Offset: 0x000A68D4
	public override float MaxHealth()
	{
		if (this.maxHealthOverride > 0f)
		{
			return this.maxHealthOverride;
		}
		return this.currentGrade.maxHealth;
	}

	// Token: 0x06001BD5 RID: 7125 RVA: 0x000A86F8 File Offset: 0x000A68F8
	public override List<global::ItemAmount> BuildCost()
	{
		return this.currentGrade.CostToBuild(global::BuildingGrade.Enum.None);
	}

	// Token: 0x06001BD6 RID: 7126 RVA: 0x000A8708 File Offset: 0x000A6908
	public override void OnHealthChanged(float oldvalue, float newvalue)
	{
		base.OnHealthChanged(oldvalue, newvalue);
		if (!base.isServer)
		{
			return;
		}
		if (Mathf.RoundToInt(oldvalue) == Mathf.RoundToInt(newvalue))
		{
			return;
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.UpdateDistance);
	}

	// Token: 0x06001BD7 RID: 7127 RVA: 0x000A8734 File Offset: 0x000A6934
	public override float RepairCostFraction()
	{
		return 1f;
	}

	// Token: 0x06001BD8 RID: 7128 RVA: 0x000A873C File Offset: 0x000A693C
	public bool CanRotate(global::BasePlayer player)
	{
		return this.IsRotatable() && this.HasRotationPrivilege(player) && !this.IsRotationBlocked();
	}

	// Token: 0x06001BD9 RID: 7129 RVA: 0x000A875C File Offset: 0x000A695C
	public bool IsRotatable()
	{
		return this.blockDefinition.grades != null && this.blockDefinition.canRotateAfterPlacement && base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x06001BDA RID: 7130 RVA: 0x000A878C File Offset: 0x000A698C
	public bool IsRotationBlocked()
	{
		if (this.children != null)
		{
			using (List<global::BaseEntity>.Enumerator enumerator = this.children.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current is global::TimedExplosive)
					{
						return true;
					}
				}
			}
		}
		if (!this.blockDefinition.checkVolumeOnRotate)
		{
			return false;
		}
		global::DeployVolume[] volumes = global::PrefabAttribute.server.FindAll<global::DeployVolume>(this.prefabID);
		return global::DeployVolume.Check(base.transform.position, base.transform.rotation, volumes, ~(1 << base.gameObject.layer));
	}

	// Token: 0x06001BDB RID: 7131 RVA: 0x000A883C File Offset: 0x000A6A3C
	public bool HasRotationPrivilege(global::BasePlayer player)
	{
		return !player.IsBuildingBlocked(base.transform.position, base.transform.rotation, this.bounds);
	}

	// Token: 0x06001BDC RID: 7132 RVA: 0x000A8864 File Offset: 0x000A6A64
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void DoRotation(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (!this.CanRotate(msg.player))
		{
			return;
		}
		if (!this.blockDefinition.canRotateAfterPlacement)
		{
			return;
		}
		if (Interface.CallHook("OnStructureRotate", this, msg.player) != null)
		{
			return;
		}
		base.transform.localRotation *= Quaternion.Euler(this.blockDefinition.rotationAmount);
		base.RefreshEntityLinks();
		base.UpdateSurroundingEntities();
		this.UpdateSkin(true);
		this.RefreshNeighbours(false);
		base.SendNetworkUpdateImmediate();
		base.ClientRPC(global::RpcTarget.NetworkGroup("RefreshSkin"));
		if (!this.globalNetworkCooldown)
		{
			this.globalNetworkCooldown = true;
			global::GlobalNetworkHandler.server.TrySendNetworkUpdate(this);
			base.CancelInvoke(new Action(this.ResetGlobalNetworkCooldown));
			base.Invoke(new Action(this.ResetGlobalNetworkCooldown), 15f);
		}
	}

	// Token: 0x06001BDD RID: 7133 RVA: 0x000A894C File Offset: 0x000A6B4C
	private void ResetGlobalNetworkCooldown()
	{
		this.globalNetworkCooldown = false;
		global::GlobalNetworkHandler.server.TrySendNetworkUpdate(this);
	}

	// Token: 0x06001BDE RID: 7134 RVA: 0x000A8960 File Offset: 0x000A6B60
	public void StopBeingRotatable()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001BDF RID: 7135 RVA: 0x000A8978 File Offset: 0x000A6B78
	public void StartBeingRotatable()
	{
		if (this.blockDefinition.grades == null)
		{
			return;
		}
		if (!this.blockDefinition.canRotateAfterPlacement)
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		base.Invoke(new Action(this.StopBeingRotatable), 600f);
	}

	// Token: 0x06001BE0 RID: 7136 RVA: 0x000A89C8 File Offset: 0x000A6BC8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.buildingBlock = Facepunch.Pool.Get<ProtoBuf.BuildingBlock>();
		info.msg.buildingBlock.model = this.modelState;
		info.msg.buildingBlock.grade = (int)this.grade;
		info.msg.buildingBlock.wallpaperID = this.wallpaperID;
		info.msg.buildingBlock.wallpaperID2 = this.wallpaperID2;
		info.msg.buildingBlock.wallpaperHealth = this.wallpaperHealth;
		info.msg.buildingBlock.wallpaperHealth2 = this.wallpaperHealth2;
		info.msg.buildingBlock.wallpaperRotation = this.wallpaperRotation;
		info.msg.buildingBlock.wallpaperRotation2 = this.wallpaperRotation2;
		if (this.customColour > 0U)
		{
			info.msg.simpleUint = Facepunch.Pool.Get<SimpleUInt>();
			info.msg.simpleUint.value = this.customColour;
		}
	}

	// Token: 0x06001BE1 RID: 7137 RVA: 0x000A8ACC File Offset: 0x000A6CCC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		this.customColour = 0U;
		if (info.msg.simpleUint != null)
		{
			this.customColour = info.msg.simpleUint.value;
		}
		if (info.msg.buildingBlock != null)
		{
			this.wallpaperID = info.msg.buildingBlock.wallpaperID;
			this.wallpaperID2 = info.msg.buildingBlock.wallpaperID2;
			this.wallpaperHealth = info.msg.buildingBlock.wallpaperHealth;
			this.wallpaperHealth2 = info.msg.buildingBlock.wallpaperHealth2;
			this.wallpaperRotation = info.msg.buildingBlock.wallpaperRotation;
			this.wallpaperRotation2 = info.msg.buildingBlock.wallpaperRotation2;
			this.SetConditionalModel(info.msg.buildingBlock.model);
			this.SetGrade((global::BuildingGrade.Enum)info.msg.buildingBlock.grade);
		}
		if (info.fromDisk)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
			this.UpdateSkin(false);
		}
	}

	// Token: 0x06001BE2 RID: 7138 RVA: 0x000A8BE8 File Offset: 0x000A6DE8
	public override void AttachToBuilding(global::DecayEntity other)
	{
		if (other != null && other is global::BuildingBlock)
		{
			base.AttachToBuilding(other.buildingID);
			global::BuildingManager.server.CheckMerge(this);
			return;
		}
		base.AttachToBuilding(global::BuildingManager.server.NewBuildingID());
	}

	// Token: 0x06001BE3 RID: 7139 RVA: 0x000A8C24 File Offset: 0x000A6E24
	public override void ServerInit()
	{
		this.blockDefinition = global::PrefabAttribute.server.Find<global::Construction>(this.prefabID);
		if (this.blockDefinition == null)
		{
			Debug.LogError("Couldn't find Construction for prefab " + this.prefabID.ToString());
		}
		base.ServerInit();
		this.UpdateSkin(false);
		if (base.HasFlag(global::BaseEntity.Flags.Reserved1) || !Rust.Application.isLoadingSave)
		{
			this.StartBeingRotatable();
		}
		if (this.CullBushes && !Rust.Application.isLoadingSave)
		{
			List<global::BushEntity> list = Facepunch.Pool.Get<List<global::BushEntity>>();
			global::Vis.Entities<global::BushEntity>(this.WorldSpaceBounds(), list, 67108864, QueryTriggerInteraction.Collide);
			foreach (global::BushEntity bushEntity in list)
			{
				if (bushEntity.isServer)
				{
					bushEntity.Kill(global::BaseNetworkable.DestroyMode.None);
				}
			}
			Facepunch.Pool.FreeUnmanaged<global::BushEntity>(ref list);
		}
	}

	// Token: 0x06001BE4 RID: 7140 RVA: 0x000A8D10 File Offset: 0x000A6F10
	public override void Hurt(global::HitInfo info)
	{
		if (!ConVar.Server.pve || !info.Initiator || !(info.Initiator is global::BasePlayer))
		{
			if (info.Initiator)
			{
				global::BasePlayer basePlayer = info.Initiator as global::BasePlayer;
				if (basePlayer != null && basePlayer.IsInTutorial)
				{
					return;
				}
			}
			if (this.HasWallpaper())
			{
				Rust.DamageType majorityDamageType = info.damageTypes.GetMajorityDamageType();
				bool flag = info.damageTypes.Contains(Rust.DamageType.Explosion);
				Rust.DamageTypeList damageTypeList = info.damageTypes.Clone();
				if (this.wallpaperProtection != null)
				{
					this.wallpaperProtection.Scale(damageTypeList, 1f);
				}
				float totalDamage = damageTypeList.Total();
				if (majorityDamageType == Rust.DamageType.Decay || flag || majorityDamageType == Rust.DamageType.Heat)
				{
					this.DamageWallpaper(totalDamage, 0);
					this.DamageWallpaper(totalDamage, 1);
				}
				else
				{
					bool flag2 = false;
					for (int i = 0; i < this.propDirection.Length; i++)
					{
						if (this.propDirection[i].IsWeakspot(base.transform, info))
						{
							flag2 = true;
							break;
						}
					}
					this.DamageWallpaper(totalDamage, flag2 ? 0 : 1);
				}
			}
			base.Hurt(info);
			return;
		}
		if (Interface.CallHook("OnPlayerPveDamage", info.Initiator, info, this) != null)
		{
			return;
		}
		(info.Initiator as global::BasePlayer).Hurt(info.damageTypes.Total(), Rust.DamageType.Generic, null, true);
	}

	// Token: 0x06001BE5 RID: 7141 RVA: 0x000A8E60 File Offset: 0x000A7060
	public override bool ShouldAlwaysBlockNoClipChecks()
	{
		return true;
	}

	// Token: 0x06001BE6 RID: 7142 RVA: 0x000A8E64 File Offset: 0x000A7064
	public override bool ShouldUseCastNoClipChecks()
	{
		return this.useCastNoClipChecks || base.ShouldUseCastNoClipChecks();
	}

	// Token: 0x170001A3 RID: 419
	// (get) Token: 0x06001BE7 RID: 7143 RVA: 0x000A8E78 File Offset: 0x000A7078
	// (set) Token: 0x06001BE8 RID: 7144 RVA: 0x000A8E80 File Offset: 0x000A7080
	public ulong wallpaperID { get; private set; }

	// Token: 0x170001A4 RID: 420
	// (get) Token: 0x06001BE9 RID: 7145 RVA: 0x000A8E8C File Offset: 0x000A708C
	// (set) Token: 0x06001BEA RID: 7146 RVA: 0x000A8E94 File Offset: 0x000A7094
	public ulong wallpaperID2 { get; private set; }

	// Token: 0x06001BEB RID: 7147 RVA: 0x000A8EA0 File Offset: 0x000A70A0
	public bool HasWallpaper()
	{
		return this.wallpaperHealth > 0f || this.wallpaperHealth2 > 0f;
	}

	// Token: 0x06001BEC RID: 7148 RVA: 0x000A8EC0 File Offset: 0x000A70C0
	public bool HasWallpaper(int side)
	{
		if (side != 0)
		{
			return this.wallpaperHealth2 > 0f;
		}
		return this.wallpaperHealth > 0f;
	}

	// Token: 0x06001BED RID: 7149 RVA: 0x000A8EE0 File Offset: 0x000A70E0
	public ulong GetWallpaperSkin(int side)
	{
		if (side != 0)
		{
			return this.wallpaperID2;
		}
		return this.wallpaperID;
	}

	// Token: 0x06001BEE RID: 7150 RVA: 0x000A8EF4 File Offset: 0x000A70F4
	public float GetWallpaperRotation(int side)
	{
		if (side != 0)
		{
			return this.wallpaperRotation2;
		}
		return this.wallpaperRotation;
	}

	// Token: 0x06001BEF RID: 7151 RVA: 0x000A8F08 File Offset: 0x000A7108
	public void SetWallpaper(ulong id, int side = 0, float rotation = 0f)
	{
		if (Interface.CallHook("OnWallpaperSet", this, id, side, rotation) != null)
		{
			return;
		}
		if (side == 0)
		{
			if (this.HasWallpaper(side) && this.wallpaperID == id && this.wallpaperRotation == rotation)
			{
				return;
			}
			this.wallpaperID = id;
			this.wallpaperHealth = 100f;
			this.wallpaperRotation = rotation;
		}
		else
		{
			if (this.HasWallpaper(side) && this.wallpaperID2 == id && this.wallpaperRotation2 == rotation)
			{
				return;
			}
			this.wallpaperID2 = id;
			this.wallpaperHealth2 = 100f;
			this.wallpaperRotation2 = rotation;
		}
		if (base.isServer)
		{
			this.SetConditionalModel(this.currentSkin.DetermineConditionalModelState(this));
			base.SendNetworkUpdateImmediate();
			base.ClientRPC(global::RpcTarget.NetworkGroup("RefreshSkin"));
		}
	}

	// Token: 0x06001BF0 RID: 7152 RVA: 0x000A8FD8 File Offset: 0x000A71D8
	public void RemoveWallpaper(int side)
	{
		if (Interface.CallHook("OnWallpaperRemove", this, side) != null)
		{
			return;
		}
		if (side == 0)
		{
			this.wallpaperHealth = -1f;
			this.wallpaperID = 0UL;
			this.wallpaperRotation = 0f;
		}
		else if (side == 1)
		{
			this.wallpaperHealth2 = -1f;
			this.wallpaperID2 = 0UL;
			this.wallpaperRotation2 = 0f;
		}
		if (base.isServer)
		{
			this.SetConditionalModel(this.currentSkin.DetermineConditionalModelState(this));
			base.SendNetworkUpdateImmediate();
			base.ClientRPC(global::RpcTarget.NetworkGroup("RefreshSkin"));
		}
	}

	// Token: 0x06001BF1 RID: 7153 RVA: 0x000A9070 File Offset: 0x000A7270
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_PickupWallpaperStart(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (!this.ShouldDisplayPickupOption(msg.player) || !this.CanCompletePickup(msg.player))
		{
			return;
		}
		bool flag = msg.read.Bool();
		if (this.HasWallpaper(flag ? 0 : 1))
		{
			global::Item item = global::ItemManager.Create(global::WallpaperPlanner.Settings.PlacementPrice.itemDef, (int)global::WallpaperPlanner.Settings.PlacementPrice.amount, 0UL, true);
			msg.player.GiveItem(item, global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
			this.RemoveWallpaper(flag ? 0 : 1);
		}
	}

	// Token: 0x06001BF2 RID: 7154 RVA: 0x000A9108 File Offset: 0x000A7308
	private void DamageWallpaper(float totalDamage, int side = 0)
	{
		if (side == 0)
		{
			this.wallpaperHealth -= totalDamage;
			if (this.wallpaperHealth <= 0f)
			{
				this.RemoveWallpaper(0);
				return;
			}
		}
		else if (side == 1)
		{
			this.wallpaperHealth2 -= totalDamage;
			if (this.wallpaperHealth2 <= 0f)
			{
				this.RemoveWallpaper(1);
			}
		}
	}

	// Token: 0x06001BF3 RID: 7155 RVA: 0x000A9164 File Offset: 0x000A7364
	public override void StabilityCheck()
	{
		base.StabilityCheck();
		if (this.HasWallpaper())
		{
			base.Invoke(new Action(this.CheckWallpaper), 0.5f);
		}
	}

	// Token: 0x06001BF4 RID: 7156 RVA: 0x000A918C File Offset: 0x000A738C
	public override void OnDecay(global::Decay decay, float decayDeltaTime)
	{
		base.OnDecay(decay, decayDeltaTime);
		if (this.HasWallpaper())
		{
			this.CheckWallpaper();
		}
	}

	// Token: 0x06001BF5 RID: 7157 RVA: 0x000A91A4 File Offset: 0x000A73A4
	public void CheckWallpaper()
	{
		if (ConVar.Creative.allUsers && ConVar.Creative.freePlacement)
		{
			return;
		}
		int side = global::WallpaperPlanner.Settings.GetSideThatMustBeInside(this);
		if (side != -1 && this.HasWallpaper(side))
		{
			global::WallpaperSettings settings = global::WallpaperPlanner.Settings;
			global::Construction construction = (settings != null) ? settings.GetConstruction(this, 0) : null;
			if (construction == null)
			{
				global::WallpaperSettings settings2 = global::WallpaperPlanner.Settings;
				construction = ((settings2 != null) ? settings2.GetConstruction(this, 1) : null);
				if (construction == null)
				{
					return;
				}
			}
			global::Socket_Base socket_Base = global::PrefabAttribute.server.FindAll<global::Socket_Base>(this.prefabID).FirstOrDefault((global::Socket_Base s) => s.socketName.Contains("wallpaper") && s.socketName.EndsWith((side == 0) ? "1" : "2"));
			if (socket_Base == null)
			{
				return;
			}
			global::SocketMod[] array = global::PrefabAttribute.server.FindAll<global::SocketMod>(construction.prefabID);
			for (int i = 0; i < array.Length; i++)
			{
				global::SocketMod_Inside socketMod_Inside = array[i] as global::SocketMod_Inside;
				if (socketMod_Inside != null && !socketMod_Inside.DoCheck(new global::Construction.Placement(default(global::Construction.Target))
				{
					position = base.transform.position + base.transform.rotation * socket_Base.localPosition,
					rotation = base.transform.rotation * socket_Base.localRotation
				}))
				{
					this.RemoveWallpaper(side);
					return;
				}
			}
		}
	}

	// Token: 0x06001BF6 RID: 7158 RVA: 0x000A9308 File Offset: 0x000A7508
	public bool CanSeeWallpaperSocket(global::BasePlayer player, int side = 0)
	{
		if (player == null)
		{
			return false;
		}
		global::WallpaperSettings settings = global::WallpaperPlanner.Settings;
		global::Construction construction = (settings != null) ? settings.GetConstruction(this, side) : null;
		if (construction == null)
		{
			return false;
		}
		Vector3 center = player.eyes.center;
		Vector3 position = player.eyes.position;
		if (!global::GamePhysics.LineOfSightRadius(center, position, 2162688, 0f, null))
		{
			return false;
		}
		global::Socket_Base socket_Base = global::PrefabAttribute.server.FindAll<global::Socket_Base>(this.prefabID).FirstOrDefault((global::Socket_Base s) => s.socketName.Contains("wallpaper") && s.socketName.EndsWith((side == 0) ? "1" : "2"));
		if (socket_Base == null)
		{
			return false;
		}
		Transform deployOffset = construction.deployOffset;
		Vector3 point = (deployOffset != null) ? deployOffset.localPosition : Vector3.zero;
		Vector3 point2 = socket_Base.rotation * point;
		Vector3 a = base.transform.position + base.transform.rotation * point2;
		bool flag = false;
		Vector3 vector = a - player.eyes.HeadRay().origin;
		if (!UnityEngine.Physics.Raycast(new Ray(player.eyes.HeadRay().origin, vector.normalized), vector.magnitude, 2097152))
		{
			flag = true;
		}
		if (!flag && construction.HasAlternativeLOSChecks())
		{
			foreach (Vector3 point3 in construction.alternativeLOSPositions)
			{
				Vector3 a2 = base.transform.position + base.transform.rotation * socket_Base.localPosition;
				Quaternion rotation = base.transform.rotation * socket_Base.localRotation;
				Vector3 direction = a2 + rotation * point3 - center;
				if (!UnityEngine.Physics.Raycast(center, direction, direction.magnitude, 2097152))
				{
					flag = true;
					break;
				}
			}
		}
		return flag;
	}

	// Token: 0x06001BF7 RID: 7159 RVA: 0x000A9500 File Offset: 0x000A7700
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return this.HasWallpaper() && (player.IsHoldingEntity<global::Hammer>() && player.CanBuild()) && ((this.HasWallpaper(0) && this.CanSeeWallpaperSocket(player, 0)) || (this.HasWallpaper(1) && this.CanSeeWallpaperSocket(player, 1)));
	}

	// Token: 0x04000C84 RID: 3204
	[NonSerialized]
	public global::Construction blockDefinition;

	// Token: 0x04000C85 RID: 3205
	private static Vector3[] outsideLookupOffsets = new Vector3[]
	{
		new Vector3(0f, 1f, 0f).normalized,
		new Vector3(1f, 1f, 0f).normalized,
		new Vector3(-1f, 1f, 0f).normalized,
		new Vector3(0f, 1f, 1f).normalized,
		new Vector3(0f, 1f, -1f).normalized
	};

	// Token: 0x04000C86 RID: 3206
	private bool forceSkinRefresh;

	// Token: 0x04000C87 RID: 3207
	private ulong lastSkinID;

	// Token: 0x04000C89 RID: 3209
	public ulong lastModelState;

	// Token: 0x04000C8B RID: 3211
	private uint lastCustomColour;

	// Token: 0x04000C8C RID: 3212
	public uint playerCustomColourToApply;

	// Token: 0x04000C8D RID: 3213
	public global::BuildingGrade.Enum grade;

	// Token: 0x04000C8E RID: 3214
	public global::BuildingGrade.Enum lastGrade = global::BuildingGrade.Enum.None;

	// Token: 0x04000C8F RID: 3215
	protected global::ConstructionSkin currentSkin;

	// Token: 0x04000C90 RID: 3216
	private global::DeferredAction skinChange;

	// Token: 0x04000C91 RID: 3217
	private MeshRenderer placeholderRenderer;

	// Token: 0x04000C92 RID: 3218
	private MeshCollider placeholderCollider;

	// Token: 0x04000C93 RID: 3219
	public static global::BuildingBlock.UpdateSkinWorkQueue updateSkinQueueServer = new global::BuildingBlock.UpdateSkinWorkQueue();

	// Token: 0x04000C94 RID: 3220
	public static readonly Translate.Phrase RotateTitle = new Translate.Phrase("rotate", "Rotate");

	// Token: 0x04000C95 RID: 3221
	public static readonly Translate.Phrase RotateDesc = new Translate.Phrase("rotate_building_desc", "Rotate or flip this block to face a different direction");

	// Token: 0x04000C96 RID: 3222
	private bool globalNetworkCooldown;

	// Token: 0x04000C97 RID: 3223
	public bool CullBushes;

	// Token: 0x04000C98 RID: 3224
	public bool CheckForPipesOnModelChange;

	// Token: 0x04000C99 RID: 3225
	public global::OBBComponent AlternativePipeBounds;

	// Token: 0x04000C9A RID: 3226
	public bool useCastNoClipChecks;

	// Token: 0x04000C9B RID: 3227
	public const int WALLPAPER_MAXHEALTH = 100;

	// Token: 0x04000C9D RID: 3229
	[HideInInspector]
	public float wallpaperHealth = -1f;

	// Token: 0x04000C9E RID: 3230
	[HideInInspector]
	public float wallpaperRotation;

	// Token: 0x04000CA0 RID: 3232
	[HideInInspector]
	public float wallpaperHealth2 = -1f;

	// Token: 0x04000CA1 RID: 3233
	[HideInInspector]
	public float wallpaperRotation2;

	// Token: 0x04000CA2 RID: 3234
	public global::ProtectionProperties wallpaperProtection;

	// Token: 0x02000169 RID: 361
	public static class BlockFlags
	{
		// Token: 0x04000CA3 RID: 3235
		public const global::BaseEntity.Flags CanRotate = global::BaseEntity.Flags.Reserved1;
	}

	// Token: 0x0200016A RID: 362
	public class UpdateSkinWorkQueue : ObjectWorkQueue<global::BuildingBlock>
	{
		// Token: 0x06001BFA RID: 7162 RVA: 0x000A9678 File Offset: 0x000A7878
		protected override void RunJob(global::BuildingBlock entity)
		{
			if (!this.ShouldAdd(entity))
			{
				return;
			}
			entity.UpdateSkin(true);
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x000A968C File Offset: 0x000A788C
		protected override bool ShouldAdd(global::BuildingBlock entity)
		{
			return entity.IsValid();
		}
	}
}
