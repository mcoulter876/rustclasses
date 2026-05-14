using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001E3 RID: 483
public class FishMount : global::StorageContainer
{
	// Token: 0x06002143 RID: 8515 RVA: 0x000CE964 File Offset: 0x000CCB64
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("FishMount.OnRpcMessage", 0))
		{
			if (rpc == 3280542489U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - UseFish ");
				}
				using (TimeWarning.New("UseFish", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3280542489U, "UseFish", this, player, 3f))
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
							this.UseFish(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in UseFish", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002144 RID: 8516 RVA: 0x000CEB18 File Offset: 0x000CCD18
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.simpleInt == null)
		{
			info.msg.simpleInt = Facepunch.Pool.Get<SimpleInt>();
		}
		info.msg.simpleInt.value = this.GetCurrentFishItemIndex;
	}

	// Token: 0x17000208 RID: 520
	// (get) Token: 0x06002145 RID: 8517 RVA: 0x000CEB54 File Offset: 0x000CCD54
	private int GetCurrentFishItemIndex
	{
		get
		{
			global::ItemModFishable itemModFishable;
			if (base.inventory.GetSlot(0) == null || !base.inventory.GetSlot(0).info.TryGetComponent<global::ItemModFishable>(out itemModFishable))
			{
				return -1;
			}
			return itemModFishable.FishMountIndex;
		}
	}

	// Token: 0x06002146 RID: 8518 RVA: 0x000CEB94 File Offset: 0x000CCD94
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		global::ItemModFishable itemModFishable;
		return item.info.TryGetComponent<global::ItemModFishable>(out itemModFishable) && itemModFishable.CanBeMounted;
	}

	// Token: 0x06002147 RID: 8519 RVA: 0x000CEBBC File Offset: 0x000CCDBC
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x06002148 RID: 8520 RVA: 0x000CEBD4 File Offset: 0x000CCDD4
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, this.GetCurrentFishItemIndex >= 0, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002149 RID: 8521 RVA: 0x000CEC00 File Offset: 0x000CCE00
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void UseFish(global::BaseEntity.RPCMessage msg)
	{
		if (!base.HasFlag(global::BaseEntity.Flags.Reserved1) || base.IsBusy())
		{
			return;
		}
		global::Effect.server.Run(this.FishInteractSound.resourcePath, base.transform.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.Invoke(new Action(this.ClearBusy), this.UseCooldown);
		base.ClientRPC(global::RpcTarget.NetworkGroup("PlayAnimation"));
	}

	// Token: 0x0600214A RID: 8522 RVA: 0x000CEC84 File Offset: 0x000CCE84
	private void ClearBusy()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x040010C9 RID: 4297
	public Animator[] FishRoots = new Animator[0];

	// Token: 0x040010CA RID: 4298
	public global::GameObjectRef FishInteractSound = new global::GameObjectRef();

	// Token: 0x040010CB RID: 4299
	public float UseCooldown = 3f;

	// Token: 0x040010CC RID: 4300
	public const global::BaseEntity.Flags HasFish = global::BaseEntity.Flags.Reserved1;
}
