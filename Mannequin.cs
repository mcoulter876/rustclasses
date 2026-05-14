using System;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000234 RID: 564
public class Mannequin : global::StorageContainer
{
	// Token: 0x06002543 RID: 9539 RVA: 0x000E8040 File Offset: 0x000E6240
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Mannequin.OnRpcMessage", 0))
		{
			if (rpc == 1116452643U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_ChangePose ");
				}
				using (TimeWarning.New("Server_ChangePose", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1116452643U, "Server_ChangePose", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1116452643U, "Server_ChangePose", this, player, 3f))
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
							this.Server_ChangePose(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_ChangePose", true);
					}
				}
				return true;
			}
			if (rpc == 1422897100U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_RequestSwap ");
				}
				using (TimeWarning.New("Server_RequestSwap", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1422897100U, "Server_RequestSwap", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1422897100U, "Server_RequestSwap", this, player, 3f))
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
							this.Server_RequestSwap(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in Server_RequestSwap", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002544 RID: 9540 RVA: 0x000E8394 File Offset: 0x000E6594
	public bool IsEquipping()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x17000268 RID: 616
	// (get) Token: 0x06002545 RID: 9541 RVA: 0x000E83A4 File Offset: 0x000E65A4
	// (set) Token: 0x06002546 RID: 9542 RVA: 0x000E83AC File Offset: 0x000E65AC
	[global::Sync(Autosave = true)]
	public int PoseIndex
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_PoseIndex;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<int>(this.__sync_PoseIndex, value))
			{
				return;
			}
			this.__sync_PoseIndex = value;
			byte nameID = this.__GetWeaverID("PoseIndex");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x17000269 RID: 617
	// (get) Token: 0x06002547 RID: 9543 RVA: 0x000E83F0 File Offset: 0x000E65F0
	// (set) Token: 0x06002548 RID: 9544 RVA: 0x000E83F8 File Offset: 0x000E65F8
	public TimeSince LastPoseChange { get; set; }

	// Token: 0x06002549 RID: 9545 RVA: 0x000E8404 File Offset: 0x000E6604
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
	}

	// Token: 0x0600254A RID: 9546 RVA: 0x000E8410 File Offset: 0x000E6610
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.mannequin == null)
		{
			info.msg.mannequin = Facepunch.Pool.Get<ProtoBuf.Mannequin>();
		}
		info.msg.mannequin.clothingItems = Facepunch.Pool.GetList<ProtoBuf.Mannequin.ClothingItem>();
		foreach (global::Item item in base.inventory.itemList)
		{
			info.msg.mannequin.clothingItems.Add(new ProtoBuf.Mannequin.ClothingItem
			{
				itemId = item.info.itemid,
				skin = item.skin,
				uid = item.uid
			});
		}
	}

	// Token: 0x0600254B RID: 9547 RVA: 0x000E84E0 File Offset: 0x000E66E0
	protected override void OnInventoryDirty()
	{
		base.OnInventoryDirty();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600254C RID: 9548 RVA: 0x000E84F0 File Offset: 0x000E66F0
	private bool IsBackpackSlot(int slot)
	{
		return (slot - 7) % 14 == 0;
	}

	// Token: 0x0600254D RID: 9549 RVA: 0x000E84FC File Offset: 0x000E66FC
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		if (!base.ItemFilter(item, targetSlot))
		{
			return false;
		}
		bool flag = item.IsBackpack();
		bool flag2 = this.IsBackpackSlot(targetSlot);
		return flag == flag2 && (!(item.info.ItemModWearable != null) || !item.info.ItemModWearable.blockFromMannequin) && this.CanAcceptItem(item, targetSlot);
	}

	// Token: 0x0600254E RID: 9550 RVA: 0x000E8558 File Offset: 0x000E6758
	private bool CanAcceptItem(global::Item newItem, int slot)
	{
		global::ItemModWearable itemModWearable;
		if (!newItem.info.TryGetComponent<global::ItemModWearable>(out itemModWearable))
		{
			return false;
		}
		for (int i = 0; i < base.inventory.capacity; i++)
		{
			global::Item slot2 = base.inventory.GetSlot(i);
			global::ItemModWearable wearable;
			if (slot2 != null && slot2.info.TryGetComponent<global::ItemModWearable>(out wearable) && !itemModWearable.CanExistWith(wearable) && slot != i)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600254F RID: 9551 RVA: 0x000E85BC File Offset: 0x000E67BC
	public void ClearEquipping()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
	}

	// Token: 0x06002550 RID: 9552 RVA: 0x000E85CC File Offset: 0x000E67CC
	public override void OnInventoryFirstCreated(global::ItemContainer container)
	{
		base.OnInventoryFirstCreated(container);
		container.flags = global::ItemContainer.Flag.Clothing;
	}

	// Token: 0x06002551 RID: 9553 RVA: 0x000E85DC File Offset: 0x000E67DC
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server]
	private void Server_ChangePose(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null || !msg.player.CanBuild(true, 1f))
		{
			return;
		}
		if (Interface.CallHook("CanMannequinChangePose", this, msg.player) != null)
		{
			return;
		}
		int num = this.PoseIndex + 1;
		if (num >= this.AvailablePoses.Length)
		{
			num = 0;
		}
		this.PoseIndex = num;
		if (this.ChangePoseSound.isValid)
		{
			global::Effect.server.Run(this.ChangePoseSound.resourcePath, base.transform.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x06002552 RID: 9554 RVA: 0x000E8674 File Offset: 0x000E6874
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	private void Server_RequestSwap(global::BaseEntity.RPCMessage msg)
	{
		if (this.IsEquipping())
		{
			return;
		}
		global::BasePlayer player = msg.player;
		if (!this.CanBeLooted(player) || player.IsDead())
		{
			return;
		}
		if (Interface.CallHook("CanMannequinSwap", this, player) != null)
		{
			return;
		}
		global::BaseLock @lock = base.GetLock();
		if (@lock != null && !@lock.OnTryToOpen(player))
		{
			player.ShowToast(global::GameTip.Styles.Error, global::PlayerInventoryErrors.ContainerLocked, false, Array.Empty<string>());
			return;
		}
		if (global::Mannequin.SwapPlayerInventoryWithContainer(msg.player, base.inventory, this.GetDropPosition(), this.GetDropVelocity(), new Func<global::Item, bool>(this.FilterItems)))
		{
			if (this.EquipSound != null)
			{
				global::Effect.server.Run(this.EquipSound.resourcePath, player, global::StringPool.Get("spine3"), Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
			}
			base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
			base.Invoke(new Action(this.ClearEquipping), 1.5f);
		}
	}

	// Token: 0x06002553 RID: 9555 RVA: 0x000E8764 File Offset: 0x000E6964
	private bool FilterItems(global::Item item)
	{
		return !(item.info.ItemModWearable != null) || !item.info.ItemModWearable.blockFromMannequin;
	}

	// Token: 0x06002554 RID: 9556 RVA: 0x000E8790 File Offset: 0x000E6990
	public static bool SwapPlayerInventoryWithContainer(global::BasePlayer player, global::ItemContainer inventory, Vector3 dropPosition, Vector3 dropVelocity, Func<global::Item, bool> filterItems = null)
	{
		bool result = false;
		for (int i = 0; i < global::Mannequin.clothingBuffer.Length; i++)
		{
			global::Item slot = player.inventory.containerWear.GetSlot(i);
			if (slot != null && (filterItems == null || filterItems(slot)))
			{
				slot.RemoveFromContainer();
				global::Mannequin.clothingBuffer[i] = slot;
			}
		}
		for (int j = 0; j < global::Mannequin.lockerBuffer.Length; j++)
		{
			global::Item slot2 = inventory.GetSlot(j);
			if (slot2 != null && (filterItems == null || filterItems(slot2)))
			{
				slot2.RemoveFromContainer();
				global::Mannequin.lockerBuffer[j] = slot2;
			}
		}
		for (int k = 0; k < global::Mannequin.clothingBuffer.Length; k++)
		{
			global::Item item = global::Mannequin.lockerBuffer[k];
			global::Item item2 = global::Mannequin.clothingBuffer[k];
			if (item != null)
			{
				result = true;
				if (item.info.category != global::ItemCategory.Attire || !item.MoveToContainer(player.inventory.containerWear, k, true, false, null, true))
				{
					item.Drop(dropPosition, dropVelocity, default(Quaternion));
				}
			}
			if (item2 != null)
			{
				result = true;
				if (!item2.MoveToContainer(inventory, k, true, false, null, true) && !item2.MoveToContainer(player.inventory.containerWear, k, true, false, null, true) && !item2.MoveToContainer(player.inventory.containerMain, -1, true, false, null, true))
				{
					item2.Drop(dropPosition, dropVelocity, default(Quaternion));
				}
			}
			global::Mannequin.clothingBuffer[k] = null;
			global::Mannequin.lockerBuffer[k] = null;
		}
		return result;
	}

	// Token: 0x06002555 RID: 9557 RVA: 0x000E8904 File Offset: 0x000E6B04
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		if (id == 0)
		{
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: PoseIndex for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<int>(writer, this.__sync_PoseIndex);
			return true;
		}
		return base.WriteSyncVar(id, writer);
	}

	// Token: 0x06002556 RID: 9558 RVA: 0x000E895C File Offset: 0x000E6B5C
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		if (id == 0)
		{
			try
			{
				int _sync_PoseIndex = this.__sync_PoseIndex;
				int _sync_PoseIndex2 = reader.Int32();
				this.__sync_PoseIndex = _sync_PoseIndex2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		}
		return base.OnSyncVar(id, reader, fromAutoSave);
	}

	// Token: 0x06002557 RID: 9559 RVA: 0x000E89AC File Offset: 0x000E6BAC
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "PoseIndex")
		{
			return 0;
		}
		return byte.MaxValue;
	}

	// Token: 0x06002558 RID: 9560 RVA: 0x000E89C4 File Offset: 0x000E6BC4
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
		this.WriteSyncVar(0, writer);
	}

	// Token: 0x06002559 RID: 9561 RVA: 0x000E89D8 File Offset: 0x000E6BD8
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
		this.OnSyncVar(0, reader, true);
	}

	// Token: 0x0600255A RID: 9562 RVA: 0x000E89EC File Offset: 0x000E6BEC
	protected override bool AutoSaveSyncVars(global::BaseNetworkable.SaveInfo save)
	{
		base.AutoSaveSyncVars(save);
		NetWrite netWrite = Network.Net.sv.StartWrite();
		this.WriteAutoSaveSyncVars(netWrite);
		ValueTuple<byte[], int> buffer = netWrite.GetBuffer();
		byte[] item = buffer.Item1;
		int item2 = buffer.Item2;
		if (this._autosaveBuffer == null)
		{
			this._autosaveBuffer = global::BaseEntity._autosaveBufferPool.Rent(item2);
		}
		if (this._autosaveBuffer.Length < item2)
		{
			global::BaseEntity._autosaveBufferPool.Return(this._autosaveBuffer);
			this._autosaveBuffer = global::BaseEntity._autosaveBufferPool.Rent(item2);
		}
		Buffer.BlockCopy(item, 0, this._autosaveBuffer, 0, item2);
		save.msg.baseEntity.syncVars = this._autosaveBuffer;
		Facepunch.Pool.Free<NetWrite>(ref netWrite);
		return true;
	}

	// Token: 0x0600255B RID: 9563 RVA: 0x000E8A98 File Offset: 0x000E6C98
	protected override bool AutoLoadSyncVars(global::BaseNetworkable.LoadInfo load)
	{
		base.AutoLoadSyncVars(load);
		if (load.msg.baseEntity != null && load.msg.baseEntity.syncVars != null)
		{
			NetRead netRead = Facepunch.Pool.Get<NetRead>();
			netRead.Init(load.msg.baseEntity.syncVars.AsSpan<byte>());
			this.ReadAutoSaveSyncVars(netRead);
			Facepunch.Pool.Free<NetRead>(ref netRead);
		}
		return true;
	}

	// Token: 0x0600255C RID: 9564 RVA: 0x000E8B00 File Offset: 0x000E6D00
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_PoseIndex = 0;
	}

	// Token: 0x0600255D RID: 9565 RVA: 0x000E8B10 File Offset: 0x000E6D10
	protected override bool ShouldInvalidateCache(byte id)
	{
		return id == 0 || base.ShouldInvalidateCache(id);
	}

	// Token: 0x0600255F RID: 9567 RVA: 0x000E8B54 File Offset: 0x000E6D54
	// Note: this type is marked as 'beforefieldinit'.
	static Mannequin()
	{
		HumanBodyBones[] array = new HumanBodyBones[49];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.B75E8A426ABC97E5121195CEFBF6EB3596FF3326EF57E9E9A53B8886FD803B73).FieldHandle);
		global::Mannequin.ValidBoneArray = array;
		global::Mannequin.clothingBuffer = new global::Item[8];
		global::Mannequin.lockerBuffer = new global::Item[8];
	}

	// Token: 0x0400139A RID: 5018
	[Header("Mannequin Settings")]
	public global::GameObjectRef EquipSound;

	// Token: 0x0400139B RID: 5019
	public global::GameObjectRef ChangePoseSound;

	// Token: 0x0400139C RID: 5020
	public GameObject SupportRoot;

	// Token: 0x0400139D RID: 5021
	public Transform MannequinSpawnPoint;

	// Token: 0x0400139E RID: 5022
	public global::BaseCollision HitBoxCollision;

	// Token: 0x0400139F RID: 5023
	public PhysicMaterial OverrideHitBoxMaterial;

	// Token: 0x040013A0 RID: 5024
	[Range(0f, 1f)]
	public float LodRange0 = 0.3f;

	// Token: 0x040013A1 RID: 5025
	[Range(0f, 1f)]
	public float LodRange1 = 0.15f;

	// Token: 0x040013A2 RID: 5026
	[Range(0f, 1f)]
	public float LodRange2 = 0.08f;

	// Token: 0x040013A3 RID: 5027
	[Range(0f, 1f)]
	public float LodRange3 = 0.02f;

	// Token: 0x040013A4 RID: 5028
	private const int BACKPACK_SLOT_INDEX = 7;

	// Token: 0x040013A5 RID: 5029
	protected static string headPartPath = "assets/prefabs/clothes/skin/mannequin/head.male.mannequin.prefab";

	// Token: 0x040013A6 RID: 5030
	protected static string torsoPartPath = "assets/prefabs/clothes/skin/mannequin/torso.male.mannequin.prefab";

	// Token: 0x040013A7 RID: 5031
	protected static string handsPartPath = "assets/prefabs/clothes/skin/mannequin/hands.male.mannequin.prefab";

	// Token: 0x040013A8 RID: 5032
	protected static string legsPartPath = "assets/prefabs/clothes/skin/mannequin/legs.male.mannequin.prefab";

	// Token: 0x040013A9 RID: 5033
	public static HumanBodyBones[] ValidBoneArray;

	// Token: 0x040013AA RID: 5034
	public global::MannequinPose[] AvailablePoses;

	// Token: 0x040013AD RID: 5037
	private static global::Item[] clothingBuffer;

	// Token: 0x040013AE RID: 5038
	private static global::Item[] lockerBuffer;

	// Token: 0x040013AF RID: 5039
	private int __sync_PoseIndex;

	// Token: 0x02000235 RID: 565
	public static class MannequinFlags
	{
		// Token: 0x040013B0 RID: 5040
		public const global::BaseEntity.Flags IsEquipping = global::BaseEntity.Flags.Reserved1;
	}
}
