using System;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200030C RID: 780
public class WallpaperPlanner : global::Planner
{
	// Token: 0x0600321E RID: 12830 RVA: 0x001413C0 File Offset: 0x0013F5C0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("WallpaperPlanner.OnRpcMessage", 0))
		{
			if (rpc == 4026651916U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_ChangeWallpaperToolSkin ");
				}
				using (TimeWarning.New("SERVER_ChangeWallpaperToolSkin", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4026651916U, "SERVER_ChangeWallpaperToolSkin", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(4026651916U, "SERVER_ChangeWallpaperToolSkin", this, player, false))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(4026651916U, "SERVER_ChangeWallpaperToolSkin", this, player))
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
							this.SERVER_ChangeWallpaperToolSkin(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SERVER_ChangeWallpaperToolSkin", true);
					}
				}
				return true;
			}
			if (rpc == 236604960U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_SwitchMode ");
				}
				using (TimeWarning.New("SERVER_SwitchMode", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(236604960U, "SERVER_SwitchMode", this, player, 10UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(236604960U, "SERVER_SwitchMode", this, player, false))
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
							this.SERVER_SwitchMode(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SERVER_SwitchMode", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700038F RID: 911
	// (get) Token: 0x0600321F RID: 12831 RVA: 0x00141724 File Offset: 0x0013F924
	public static global::WallpaperSettings Settings
	{
		get
		{
			if (global::WallpaperPlanner._settings == null)
			{
				global::WallpaperPlanner._settings = FileSystem.Load<global::WallpaperSettings>("Assets/Prefabs/Wallpaper/Wallpaper Settings.asset", true);
			}
			return global::WallpaperPlanner._settings;
		}
	}

	// Token: 0x17000390 RID: 912
	// (get) Token: 0x06003220 RID: 12832 RVA: 0x00141748 File Offset: 0x0013F948
	public global::ItemAmount placementPrice
	{
		get
		{
			return global::WallpaperPlanner.Settings.PlacementPrice;
		}
	}

	// Token: 0x17000391 RID: 913
	// (get) Token: 0x06003221 RID: 12833 RVA: 0x00141754 File Offset: 0x0013F954
	public override bool isTypeDeployable
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003222 RID: 12834 RVA: 0x00141758 File Offset: 0x0013F958
	public override global::Deployable GetDeployable(NetworkableId entityId)
	{
		if (entityId.IsValid)
		{
			global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(entityId) as global::BaseEntity;
			return global::WallpaperPlanner.Settings.GetDeployable(baseEntity as global::BuildingBlock);
		}
		return null;
	}

	// Token: 0x06003223 RID: 12835 RVA: 0x00141794 File Offset: 0x0013F994
	public ulong GetSkinIDForCategory(global::WallpaperSettings.Category category)
	{
		switch (category)
		{
		case global::WallpaperSettings.Category.Wall:
			return this.wallSkinID;
		case global::WallpaperSettings.Category.Floor:
			return this.flooringSkinID;
		case global::WallpaperSettings.Category.Ceiling:
			return this.ceilingSkinID;
		default:
			return 0UL;
		}
	}

	// Token: 0x06003224 RID: 12836 RVA: 0x001417C4 File Offset: 0x0013F9C4
	public override global::BaseEntity DoBuild(global::Construction.Target target, global::Construction component)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			return null;
		}
		global::BuildingBlock buildingBlock = target.entity as global::BuildingBlock;
		if (buildingBlock != null)
		{
			int side = target.socket.socketName.EndsWith("1") ? 0 : 1;
			if (!buildingBlock.CanSeeWallpaperSocket(base.GetOwnerPlayer(), side))
			{
				return null;
			}
			bool flag = buildingBlock.HasWallpaper(side);
			if (flag && buildingBlock.GetWallpaperSkin(side) == this.skinID)
			{
				float y = component.rotationAmount.y;
				int num = Mathf.RoundToInt(target.rotation.y / y) * (int)y % 360;
				int num2 = Mathf.RoundToInt(buildingBlock.GetWallpaperRotation(side) / y) * (int)y % 360;
				if (num == num2 || (num + 180) % 360 == num2)
				{
					return null;
				}
			}
			if (!flag)
			{
				this.PayForPlacement(ownerPlayer, component);
			}
			global::WallpaperSettings.Category category = global::WallpaperPlanner.Settings.GetCategory(buildingBlock, side);
			ulong skinIDForCategory = this.GetSkinIDForCategory(category);
			buildingBlock.SetWallpaper(skinIDForCategory, side, target.rotation.y);
			if (component.deployable.placeEffect.isValid)
			{
				global::Effect.server.Run(component.deployable.placeEffect.resourcePath, buildingBlock.transform.TransformPoint(target.socket.worldPosition), buildingBlock.transform.up, null, false, null, 0, global::Effect.Type.Generic);
			}
			Facepunch.Rust.Analytics.Azure.OnWallpaperPlaced(ownerPlayer, buildingBlock, this.skinID, side, false);
		}
		return null;
	}

	// Token: 0x06003225 RID: 12837 RVA: 0x00141938 File Offset: 0x0013FB38
	public override void PayForPlacement(global::BasePlayer player, global::Construction component)
	{
		if (Interface.CallHook("OnPayForPlacement", player, this, component) != null)
		{
			return;
		}
		if (player.IsInCreativeMode && ConVar.Creative.freeBuild)
		{
			return;
		}
		player.inventory.Take(null, this.placementPrice.itemid, (int)this.placementPrice.amount);
		player.Command("note.inv", new object[]
		{
			this.placementPrice.itemid,
			(int)this.placementPrice.amount * -1
		});
	}

	// Token: 0x06003226 RID: 12838 RVA: 0x001419C4 File Offset: 0x0013FBC4
	public override bool CanAffordToPlace(global::Construction component)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		return ownerPlayer && ((ownerPlayer.IsInCreativeMode && ConVar.Creative.freeBuild) || (float)ownerPlayer.inventory.GetAmount(this.placementPrice.itemid, false) >= this.placementPrice.amount);
	}

	// Token: 0x06003227 RID: 12839 RVA: 0x00141A1C File Offset: 0x0013FC1C
	protected override void GetConstructionCost(ItemAmountList list, global::Construction component)
	{
		list.amount.Clear();
		list.itemID.Clear();
		list.itemID.Add(this.placementPrice.itemid);
		list.amount.Add((float)((int)this.placementPrice.amount));
	}

	// Token: 0x06003228 RID: 12840 RVA: 0x00141A70 File Offset: 0x0013FC70
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	private void SERVER_ChangeWallpaperToolSkin(global::BaseEntity.RPCMessage msg)
	{
		int num = msg.read.Int32();
		int num2 = msg.read.Int32();
		global::BasePlayer player = msg.player;
		if (player == null || player != base.GetOwnerPlayer())
		{
			return;
		}
		if (num2 < 0 || num2 > 3)
		{
			return;
		}
		if (player.AllSkinsLocked)
		{
			return;
		}
		if (num != 0 && !player.AllSkinsUnlocked && !player.blueprints.CheckSkinOwnership(num, player.userID))
		{
			return;
		}
		ulong skinID = global::ItemDefinition.FindSkin(global::WallpaperSettings.GetItemDefForCategory((global::WallpaperSettings.Category)num2).itemid, num);
		switch (num2)
		{
		case 1:
			this.wallSkinID = skinID;
			break;
		case 2:
			this.flooringSkinID = skinID;
			break;
		case 3:
			this.ceilingSkinID = skinID;
			break;
		}
		this.skinID = skinID;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_ChangeSkin"), this.skinID, (int)this.currentMode);
	}

	// Token: 0x06003229 RID: 12841 RVA: 0x00141B5C File Offset: 0x0013FD5C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(10UL)]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	public void SERVER_SwitchMode(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null || player != base.GetOwnerPlayer())
		{
			return;
		}
		int num = msg.read.Int32();
		if (this.currentMode == (global::WallpaperSettings.Category)num)
		{
			return;
		}
		if (num < 0 || num > 3)
		{
			return;
		}
		this.currentMode = (global::WallpaperSettings.Category)num;
		switch (this.currentMode)
		{
		case global::WallpaperSettings.Category.Wall:
			this.skinID = this.wallSkinID;
			break;
		case global::WallpaperSettings.Category.Floor:
			this.skinID = this.flooringSkinID;
			break;
		case global::WallpaperSettings.Category.Ceiling:
			this.skinID = this.ceilingSkinID;
			break;
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_SwitchMode"), this.skinID, (int)this.currentMode);
	}

	// Token: 0x0600322A RID: 12842 RVA: 0x00141C10 File Offset: 0x0013FE10
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.wallpaperTool == null)
		{
			info.msg.wallpaperTool = Facepunch.Pool.Get<WallpaperTool>();
			info.msg.wallpaperTool.wallSkinID = this.wallSkinID;
			info.msg.wallpaperTool.flooringSkinID = this.flooringSkinID;
			info.msg.wallpaperTool.ceilingSkinID = this.ceilingSkinID;
		}
	}

	// Token: 0x0600322B RID: 12843 RVA: 0x00141C84 File Offset: 0x0013FE84
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.wallpaperTool != null)
		{
			this.wallSkinID = info.msg.wallpaperTool.wallSkinID;
			this.flooringSkinID = info.msg.wallpaperTool.flooringSkinID;
			this.ceilingSkinID = info.msg.wallpaperTool.ceilingSkinID;
		}
	}

	// Token: 0x04001D30 RID: 7472
	private ulong wallSkinID;

	// Token: 0x04001D31 RID: 7473
	private ulong flooringSkinID;

	// Token: 0x04001D32 RID: 7474
	private ulong ceilingSkinID;

	// Token: 0x04001D33 RID: 7475
	private global::WallpaperSettings.Category currentMode = global::WallpaperSettings.Category.Wall;

	// Token: 0x04001D34 RID: 7476
	private static global::WallpaperSettings _settings;

	// Token: 0x04001D35 RID: 7477
	public global::GameObjectRef SkinSelectPanel;

	// Token: 0x04001D36 RID: 7478
	public GameObject[] thirdPersonModels;
}
