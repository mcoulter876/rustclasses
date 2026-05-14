using System;
using ConVar;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020000E3 RID: 227
public class BaseLiquidVessel : global::AttackEntity
{
	// Token: 0x06001340 RID: 4928 RVA: 0x00068FB0 File Offset: 0x000671B0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseLiquidVessel.OnRpcMessage", 0))
		{
			if (rpc == 4013436649U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DoDrink ");
				}
				using (TimeWarning.New("DoDrink", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(4013436649U, "DoDrink", this, player))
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
							this.DoDrink(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in DoDrink", true);
					}
				}
				return true;
			}
			if (rpc == 2781345828U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SendFilling ");
				}
				using (TimeWarning.New("SendFilling", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(2781345828U, "SendFilling", this, player, false))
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
							this.SendFilling(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SendFilling", true);
					}
				}
				return true;
			}
			if (rpc == 3038767821U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ThrowContents ");
				}
				using (TimeWarning.New("ThrowContents", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3038767821U, "ThrowContents", this, player, false))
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
							this.ThrowContents(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in ThrowContents", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001341 RID: 4929 RVA: 0x00069424 File Offset: 0x00067624
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRepeating(new Action(this.FillCheck), 1f, 1f);
	}

	// Token: 0x06001342 RID: 4930 RVA: 0x00069448 File Offset: 0x00067648
	public override void OnHeldChanged()
	{
		base.OnHeldChanged();
		if (base.IsDisabled())
		{
			this.StopFilling();
		}
		if (!this.hasLid)
		{
			this.DoThrow(base.transform.position, Vector3.zero);
			global::Item item = this.GetItem();
			if (item == null || item.contents == null)
			{
				return;
			}
			item.contents.SetLocked(base.IsDisabled(), false);
			base.SendNetworkUpdateImmediate();
		}
	}

	// Token: 0x06001343 RID: 4931 RVA: 0x000694B4 File Offset: 0x000676B4
	public void SetFilling(bool isFilling)
	{
		base.SetFlag(global::BaseEntity.Flags.Open, isFilling, false, true);
		if (isFilling)
		{
			this.StartFilling();
		}
		else
		{
			this.StopFilling();
		}
		this.OnSetFilling(isFilling);
	}

	// Token: 0x06001344 RID: 4932 RVA: 0x000694D8 File Offset: 0x000676D8
	public virtual void OnSetFilling(bool flag)
	{
	}

	// Token: 0x06001345 RID: 4933 RVA: 0x000694DC File Offset: 0x000676DC
	public void StartFilling()
	{
		float num = UnityEngine.Time.realtimeSinceStartup - this.lastFillTime;
		this.StopFilling();
		base.InvokeRepeating(new Action(this.FillCheck), 0f, 0.3f);
		if (num > 0.2f)
		{
			global::LiquidContainer facingLiquidContainer = this.GetFacingLiquidContainer();
			if (facingLiquidContainer != null && facingLiquidContainer.GetLiquidItem() != null)
			{
				if (this.fillFromContainer.isValid)
				{
					global::Effect.server.Run(this.fillFromContainer.resourcePath, facingLiquidContainer.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
				}
				base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_StartFillingSoundsContainer"));
			}
			else if (this.CanFillFromWorld())
			{
				if (this.fillFromWorld.isValid)
				{
					global::Effect.server.Run(this.fillFromWorld.resourcePath, base.GetOwnerPlayer(), 0U, Vector3.zero, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
				}
				base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_StartFillingSoundsWorld"));
			}
		}
		this.lastFillTime = UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x06001346 RID: 4934 RVA: 0x000695D4 File Offset: 0x000677D4
	public void StopFilling()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_StopFillingSounds"));
		base.CancelInvoke(new Action(this.FillCheck));
	}

	// Token: 0x06001347 RID: 4935 RVA: 0x000695F8 File Offset: 0x000677F8
	public void FillCheck()
	{
		if (base.isClient)
		{
			return;
		}
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (!ownerPlayer)
		{
			return;
		}
		float f = (UnityEngine.Time.realtimeSinceStartup - this.lastFillTime) * this.fillMlPerSec;
		Vector3 pos = ownerPlayer.transform.position - new Vector3(0f, 1f, 0f);
		global::LiquidContainer facingLiquidContainer = this.GetFacingLiquidContainer();
		if (Interface.CallHook("OnLiquidVesselFill", this, ownerPlayer, facingLiquidContainer) != null)
		{
			return;
		}
		if (facingLiquidContainer == null && this.CanFillFromWorld())
		{
			global::Item contents = this.GetContents();
			global::ItemDefinition itemDefinition = global::WaterResource.SV_GetAtPoint(pos);
			if (contents != null && contents.info.itemid != itemDefinition.itemid)
			{
				if (this.timeSinceLastToast > 5f)
				{
					this.timeSinceLastToast = 0f;
					ownerPlayer.ShowToast(global::GameTip.Styles.Red_Normal, global::BaseLiquidVessel.DifferentLiquidType, false, Array.Empty<string>());
				}
				return;
			}
			this.AddLiquid(itemDefinition, Mathf.FloorToInt(f));
		}
		else if (facingLiquidContainer != null && facingLiquidContainer.HasLiquidItem())
		{
			int num = Mathf.CeilToInt((1f - this.HeldFraction()) * (float)this.MaxHoldable());
			if (num > 0)
			{
				this.GetContents();
				global::Item liquidItem = facingLiquidContainer.GetLiquidItem();
				int num2 = Mathf.Min(Mathf.CeilToInt(f), Mathf.Min(liquidItem.amount, num));
				this.AddLiquid(liquidItem.info, num2);
				liquidItem.UseItem(num2);
				facingLiquidContainer.OpenTap(2f);
			}
		}
		this.lastFillTime = UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x06001348 RID: 4936 RVA: 0x00069778 File Offset: 0x00067978
	public void LoseWater(int amount)
	{
		if (base.UsingInfiniteAmmoCheat)
		{
			return;
		}
		global::Item contents = this.GetContents();
		if (contents != null)
		{
			contents.UseItem(amount);
			contents.MarkDirty();
			base.SendNetworkUpdateImmediate();
		}
	}

	// Token: 0x06001349 RID: 4937 RVA: 0x000697AC File Offset: 0x000679AC
	public void AddLiquid(global::ItemDefinition liquidType, int amount)
	{
		if (amount <= 0)
		{
			return;
		}
		global::Item item = this.GetItem();
		global::Item item2 = item.contents.GetSlot(0);
		global::ItemModContainer component = item.info.GetComponent<global::ItemModContainer>();
		if (item2 != null)
		{
			int num = Mathf.Clamp(item2.amount + amount, 0, component.maxStackSize);
			global::ItemDefinition itemDefinition = global::WaterResource.Merge(item2.info, liquidType);
			if (itemDefinition != item2.info)
			{
				item2.Remove(0f);
				item2 = global::ItemManager.Create(itemDefinition, num, 0UL, true);
				item2.MoveToContainer(item.contents, -1, true, false, null, true);
			}
			else
			{
				item2.amount = num;
			}
			global::ItemContainer contents = item.contents;
			if (contents != null)
			{
				Action<global::Item, int> onItemAddedToStack = contents.onItemAddedToStack;
				if (onItemAddedToStack != null)
				{
					onItemAddedToStack(item2, amount);
				}
			}
			item2.MarkDirty();
			base.SendNetworkUpdateImmediate();
			return;
		}
		global::Item item3 = global::ItemManager.Create(liquidType, amount, 0UL, true);
		if (item3 != null)
		{
			item3.MoveToContainer(item.contents, -1, true, false, null, true);
		}
		global::ItemContainer contents2 = item.contents;
		if (contents2 == null)
		{
			return;
		}
		Action<global::Item, int> onItemAddedToStack2 = contents2.onItemAddedToStack;
		if (onItemAddedToStack2 == null)
		{
			return;
		}
		onItemAddedToStack2(item3, amount);
	}

	// Token: 0x0600134A RID: 4938 RVA: 0x000698B0 File Offset: 0x00067AB0
	public global::Item GetContents()
	{
		global::Item item = this.GetItem();
		if (item == null || item.contents == null)
		{
			return null;
		}
		global::Item slot = item.contents.GetSlot(0);
		if (slot == null)
		{
			return null;
		}
		return slot;
	}

	// Token: 0x0600134B RID: 4939 RVA: 0x000698E4 File Offset: 0x00067AE4
	public int AmountHeld()
	{
		global::Item contents = this.GetContents();
		if (contents == null)
		{
			return 0;
		}
		return contents.amount;
	}

	// Token: 0x0600134C RID: 4940 RVA: 0x00069904 File Offset: 0x00067B04
	public float HeldFraction()
	{
		global::Item item = this.GetItem();
		if (item == null || item.contents == null)
		{
			return 0f;
		}
		return (float)this.AmountHeld() / (float)this.MaxHoldable();
	}

	// Token: 0x0600134D RID: 4941 RVA: 0x00069938 File Offset: 0x00067B38
	public int MaxHoldable()
	{
		global::Item item = this.GetItem();
		if (item == null || item.contents == null)
		{
			return 1;
		}
		return this.GetItem().info.GetComponent<global::ItemModContainer>().maxStackSize;
	}

	// Token: 0x0600134E RID: 4942 RVA: 0x00069970 File Offset: 0x00067B70
	public bool CanDrink()
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (!ownerPlayer)
		{
			return false;
		}
		if (!ownerPlayer.metabolism.CanConsume())
		{
			return false;
		}
		if (!this.canDrinkFrom)
		{
			return false;
		}
		global::Item item = this.GetItem();
		return item != null && item.contents != null && item.contents.itemList != null && item.contents.itemList.Count != 0;
	}

	// Token: 0x0600134F RID: 4943 RVA: 0x000699E4 File Offset: 0x00067BE4
	private bool IsWeaponBusy()
	{
		return UnityEngine.Time.realtimeSinceStartup < this.nextFreeTime;
	}

	// Token: 0x06001350 RID: 4944 RVA: 0x000699F4 File Offset: 0x00067BF4
	private void SetBusyFor(float dur)
	{
		this.nextFreeTime = UnityEngine.Time.realtimeSinceStartup + dur;
	}

	// Token: 0x06001351 RID: 4945 RVA: 0x00069A04 File Offset: 0x00067C04
	private void ClearBusy()
	{
		this.nextFreeTime = UnityEngine.Time.realtimeSinceStartup - 1f;
	}

	// Token: 0x06001352 RID: 4946 RVA: 0x00069A18 File Offset: 0x00067C18
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void DoDrink(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		global::Item item = this.GetItem();
		if (item == null)
		{
			return;
		}
		if (item.contents == null)
		{
			return;
		}
		if (!msg.player.metabolism.CanConsume())
		{
			return;
		}
		foreach (global::Item item2 in item.contents.itemList)
		{
			global::ItemModConsume component = item2.info.GetComponent<global::ItemModConsume>();
			if (!(component == null) && component.CanDoAction(item2, msg.player))
			{
				component.DoAction(item2, msg.player);
				global::ItemContainer contents = item.contents;
				if (contents == null)
				{
					break;
				}
				Action<global::Item, int> onItemRemovedFromStack = contents.onItemRemovedFromStack;
				if (onItemRemovedFromStack == null)
				{
					break;
				}
				onItemRemovedFromStack(item2, 0);
				break;
			}
		}
	}

	// Token: 0x06001353 RID: 4947 RVA: 0x00069AF0 File Offset: 0x00067CF0
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	private void ThrowContents(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			return;
		}
		this.DoThrow(ownerPlayer.eyes.position + ownerPlayer.eyes.BodyForward() * 1f, ownerPlayer.estimatedVelocity + ownerPlayer.eyes.BodyForward() * this.throwScale);
		global::Effect.server.Run(this.ThrowEffect3P.resourcePath, ownerPlayer.transform.position, ownerPlayer.eyes.BodyForward(), ownerPlayer.net.connection, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x06001354 RID: 4948 RVA: 0x00069B90 File Offset: 0x00067D90
	public void DoThrow(Vector3 pos, Vector3 velocity)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			return;
		}
		global::Item item = this.GetItem();
		if (item == null)
		{
			return;
		}
		if (item.contents == null)
		{
			return;
		}
		global::Item slot = item.contents.GetSlot(0);
		if (slot != null && slot.amount > 0)
		{
			Ray ray = new Ray(ownerPlayer.eyes.position, ownerPlayer.eyes.BodyForward());
			float num = 1f;
			RaycastHit raycastHit;
			if (global::GamePhysics.Trace(ray, 0f, out raycastHit, num, 1084293377, QueryTriggerInteraction.UseGlobal, null))
			{
				num = Mathf.Clamp01(raycastHit.distance - 0.1f);
			}
			Vector3 point = ray.GetPoint(num);
			global::WaterBall waterBall = global::GameManager.server.CreateEntity(this.thrownWaterObject.resourcePath, point, Quaternion.identity, true) as global::WaterBall;
			if (waterBall)
			{
				waterBall.liquidType = slot.info;
				waterBall.waterAmount = slot.amount;
				waterBall.transform.position = point;
				waterBall.SetVelocity(velocity);
				waterBall.Spawn();
			}
			slot.UseItem(slot.amount);
			global::ItemContainer contents = item.contents;
			if (contents != null)
			{
				Action<global::Item, bool> onItemAddedRemoved = contents.onItemAddedRemoved;
				if (onItemAddedRemoved != null)
				{
					onItemAddedRemoved(slot, false);
				}
			}
			slot.MarkDirty();
			base.SendNetworkUpdateImmediate();
		}
	}

	// Token: 0x06001355 RID: 4949 RVA: 0x00069CD8 File Offset: 0x00067ED8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	private void SendFilling(global::BaseEntity.RPCMessage msg)
	{
		bool filling = msg.read.Bit();
		this.SetFilling(filling);
	}

	// Token: 0x06001356 RID: 4950 RVA: 0x00069CF8 File Offset: 0x00067EF8
	public bool CanFillFromWorld()
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		bool flag;
		return ownerPlayer && (!ownerPlayer.IsInWaterVolume(base.transform.position, out flag) || flag) && ownerPlayer.WaterFactor() >= 0.05f;
	}

	// Token: 0x06001357 RID: 4951 RVA: 0x00069D40 File Offset: 0x00067F40
	public bool CanThrow()
	{
		return this.HeldFraction() > this.minThrowFrac;
	}

	// Token: 0x06001358 RID: 4952 RVA: 0x00069D50 File Offset: 0x00067F50
	public global::LiquidContainer GetFacingLiquidContainer()
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (!ownerPlayer || ownerPlayer.eyes == null)
		{
			return null;
		}
		RaycastHit hit;
		if (UnityEngine.Physics.Raycast(ownerPlayer.eyes.HeadRay(), out hit, 2f, 1237003025))
		{
			global::BaseEntity baseEntity = hit.GetEntity();
			if (baseEntity && !hit.collider.gameObject.CompareTag("Not Player Usable") && !hit.collider.gameObject.CompareTag("Usable Primary"))
			{
				baseEntity = baseEntity.ToServer<global::BaseEntity>();
				return baseEntity.GetComponent<global::LiquidContainer>();
			}
		}
		return null;
	}

	// Token: 0x040005E6 RID: 1510
	[Header("Liquid Vessel")]
	public global::GameObjectRef thrownWaterObject;

	// Token: 0x040005E7 RID: 1511
	public global::GameObjectRef ThrowEffect3P;

	// Token: 0x040005E8 RID: 1512
	public global::SoundDefinition throwSound3P;

	// Token: 0x040005E9 RID: 1513
	public global::GameObjectRef fillFromContainer;

	// Token: 0x040005EA RID: 1514
	public global::GameObjectRef fillFromWorld;

	// Token: 0x040005EB RID: 1515
	public global::SoundDefinition fillFromContainerStartSoundDef;

	// Token: 0x040005EC RID: 1516
	public global::SoundDefinition fillFromContainerSoundDef;

	// Token: 0x040005ED RID: 1517
	public global::SoundDefinition fillFromWorldStartSoundDef;

	// Token: 0x040005EE RID: 1518
	public global::SoundDefinition fillFromWorldSoundDef;

	// Token: 0x040005EF RID: 1519
	public bool hasLid;

	// Token: 0x040005F0 RID: 1520
	public float throwScale = 10f;

	// Token: 0x040005F1 RID: 1521
	public bool canDrinkFrom;

	// Token: 0x040005F2 RID: 1522
	public bool updateVMWater;

	// Token: 0x040005F3 RID: 1523
	public float minThrowFrac;

	// Token: 0x040005F4 RID: 1524
	public bool useThrowAnim;

	// Token: 0x040005F5 RID: 1525
	public float fillMlPerSec = 500f;

	// Token: 0x040005F6 RID: 1526
	public static Translate.Phrase DifferentLiquidType = new Translate.Phrase("fill_different_liquid_type", "You can't mix different liquids");

	// Token: 0x040005F7 RID: 1527
	private float lastFillTime;

	// Token: 0x040005F8 RID: 1528
	private TimeSince timeSinceLastToast;

	// Token: 0x040005F9 RID: 1529
	private float nextFreeTime;
}
