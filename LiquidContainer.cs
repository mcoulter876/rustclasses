using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200022B RID: 555
public class LiquidContainer : global::ContainerIOEntity
{
	// Token: 0x060024A5 RID: 9381 RVA: 0x000E3E30 File Offset: 0x000E2030
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("LiquidContainer.OnRpcMessage", 0))
		{
			if (rpc == 2002733690U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SVDrink ");
				}
				using (TimeWarning.New("SVDrink", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2002733690U, "SVDrink", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SVDrink(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SVDrink", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000259 RID: 601
	// (get) Token: 0x060024A6 RID: 9382 RVA: 0x000E3FE4 File Offset: 0x000E21E4
	public override bool IsGravitySource
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700025A RID: 602
	// (get) Token: 0x060024A7 RID: 9383 RVA: 0x000E3FE8 File Offset: 0x000E21E8
	protected override bool DisregardGravityRestrictionsOnLiquid
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved8) || base.DisregardGravityRestrictionsOnLiquid;
		}
	}

	// Token: 0x060024A8 RID: 9384 RVA: 0x000E4000 File Offset: 0x000E2200
	public override bool AllowWireConnections()
	{
		return (base.HasParent() && this.parentEntity.Get(base.isServer) != null && this.parentEntity.Get(base.isServer) is global::VehicleModuleStorage) || base.AllowWireConnections();
	}

	// Token: 0x060024A9 RID: 9385 RVA: 0x000E4050 File Offset: 0x000E2250
	public override bool IsRootEntity()
	{
		return true;
	}

	// Token: 0x060024AA RID: 9386 RVA: 0x000E4054 File Offset: 0x000E2254
	private bool CanAcceptItem(global::Item item, int count)
	{
		if (this.ValidItems == null || this.ValidItems.Length == 0)
		{
			return true;
		}
		global::ItemDefinition[] validItems = this.ValidItems;
		for (int i = 0; i < validItems.Length; i++)
		{
			if (validItems[i] == item.info)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060024AB RID: 9387 RVA: 0x000E409C File Offset: 0x000E229C
	public override void ServerInit()
	{
		this.updateDrainAmountAction = new Action(this.UpdateDrainAmount);
		this.pushLiquidAction = new Action(this.PushLiquidThroughOutputs);
		this.deductFuelAction = new Action(this.DeductFuel);
		this.updatePushLiquidTargetsAction = new Action(this.UpdatePushLiquidTargets);
		base.ServerInit();
		if (this.startingAmount > 0)
		{
			base.inventory.AddItem(this.defaultLiquid, this.startingAmount, 0UL, global::ItemContainer.LimitStack.Existing);
		}
		if (this.autofillOutputs && this.HasLiquidItem())
		{
			this.UpdatePushLiquidTargets();
		}
		global::ItemContainer inventory = base.inventory;
		inventory.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(inventory.canAcceptItem, new Func<global::Item, int, bool>(this.CanAcceptItem));
	}

	// Token: 0x060024AC RID: 9388 RVA: 0x000E4158 File Offset: 0x000E2358
	public override void OnCircuitChanged(bool forceUpdate)
	{
		base.OnCircuitChanged(forceUpdate);
		this.ClearDrains();
		base.Invoke(this.updateDrainAmountAction, 0.1f);
		if (this.autofillOutputs && this.HasLiquidItem())
		{
			base.Invoke(this.updatePushLiquidTargetsAction, 0.1f);
		}
	}

	// Token: 0x060024AD RID: 9389 RVA: 0x000E41A4 File Offset: 0x000E23A4
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		this.UpdateOnFlag();
		base.MarkDirtyForceUpdateOutputs();
		base.Invoke(this.updateDrainAmountAction, 0.1f);
		if (this.connectedList.Count > 0)
		{
			List<global::IOEntity> list = Facepunch.Pool.Get<List<global::IOEntity>>();
			foreach (global::IOEntity ioentity in this.connectedList)
			{
				if (ioentity != null)
				{
					list.Add(ioentity);
				}
			}
			foreach (global::IOEntity ioentity2 in list)
			{
				ioentity2.SendChangedToRoot(true);
			}
			Facepunch.Pool.FreeUnmanaged<global::IOEntity>(ref list);
		}
		if (this.HasLiquidItem() && this.autofillOutputs)
		{
			base.Invoke(this.updatePushLiquidTargetsAction, 0.1f);
		}
		if (added)
		{
			this.waterTransferStartTime = 10f;
		}
	}

	// Token: 0x060024AE RID: 9390 RVA: 0x000E42B0 File Offset: 0x000E24B0
	private void ClearDrains()
	{
		foreach (global::IOEntity ioentity in this.connectedList)
		{
			if (ioentity != null)
			{
				ioentity.SetFuelType(null, null);
			}
		}
		this.connectedList.Clear();
	}

	// Token: 0x060024AF RID: 9391 RVA: 0x000E4318 File Offset: 0x000E2518
	public override int GetCurrentEnergy()
	{
		return Mathf.Clamp(this.GetLiquidCount(), 0, this.maxOutputFlow);
	}

	// Token: 0x060024B0 RID: 9392 RVA: 0x000E432C File Offset: 0x000E252C
	public override int CalculateCurrentEnergy(int inputAmount, int inputSlot)
	{
		if (!this.HasLiquidItem())
		{
			return base.CalculateCurrentEnergy(inputAmount, inputSlot);
		}
		return this.GetCurrentEnergy();
	}

	// Token: 0x060024B1 RID: 9393 RVA: 0x000E4348 File Offset: 0x000E2548
	private void UpdateDrainAmount()
	{
		int value = 0;
		global::Item liquidItem = this.GetLiquidItem();
		if (liquidItem != null)
		{
			foreach (global::IOEntity.IOSlot ioslot in this.outputs)
			{
				if (ioslot.connectedTo.Get(true) != null)
				{
					this.CalculateDrain(ioslot.connectedTo.Get(true), base.transform.TransformPoint(ioslot.handlePosition), global::IOEntity.backtracking * 2, ref value, this, (liquidItem != null) ? liquidItem.info : null);
				}
			}
		}
		this.currentDrainAmount = Mathf.Clamp(value, 0, this.maxOutputFlow);
		if (this.currentDrainAmount <= 0 && base.IsInvoking(this.deductFuelAction))
		{
			base.CancelInvoke(this.deductFuelAction);
			return;
		}
		if (this.currentDrainAmount > 0 && !base.IsInvoking(this.deductFuelAction))
		{
			base.InvokeRepeating(this.deductFuelAction, 0f, 1f);
		}
	}

	// Token: 0x1700025B RID: 603
	// (get) Token: 0x060024B2 RID: 9394 RVA: 0x000E4430 File Offset: 0x000E2630
	public override bool BlockFluidDraining
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060024B3 RID: 9395 RVA: 0x000E4434 File Offset: 0x000E2634
	private void CalculateDrain(global::IOEntity ent, Vector3 fromSlotWorld, int depth, ref int amount, global::IOEntity lastEntity, global::ItemDefinition waterType)
	{
		if (ent == this || depth <= 0 || ent == null || lastEntity == null)
		{
			return;
		}
		if (ent is global::LiquidContainer)
		{
			return;
		}
		if (!ent.BlockFluidDraining && ent.HasFlag(global::BaseEntity.Flags.On))
		{
			int num = ent.DesiredPower(0);
			amount += num;
			ent.SetFuelType(waterType, this);
			this.connectedList.Add(ent);
		}
		if (ent.AllowLiquidPassthrough(lastEntity, fromSlotWorld, false))
		{
			foreach (global::IOEntity.IOSlot ioslot in ent.outputs)
			{
				if (ioslot.connectedTo.Get(true) != null && ioslot.connectedTo.Get(true) != ent)
				{
					this.CalculateDrain(ioslot.connectedTo.Get(true), ent.transform.TransformPoint(ioslot.handlePosition), depth - 1, ref amount, ent, waterType);
				}
			}
		}
	}

	// Token: 0x060024B4 RID: 9396 RVA: 0x000E451C File Offset: 0x000E271C
	public override void UpdateOutputs()
	{
		base.UpdateOutputs();
		if (UnityEngine.Time.realtimeSinceStartup - this.lastOutputDrainUpdate < 0.2f)
		{
			return;
		}
		this.lastOutputDrainUpdate = UnityEngine.Time.realtimeSinceStartup;
		this.ClearDrains();
		base.Invoke(this.updateDrainAmountAction, 0.1f);
	}

	// Token: 0x060024B5 RID: 9397 RVA: 0x000E455C File Offset: 0x000E275C
	private void DeductFuel()
	{
		if (this.HasLiquidItem())
		{
			global::Item liquidItem = this.GetLiquidItem();
			liquidItem.amount -= this.currentDrainAmount;
			liquidItem.MarkDirty();
			if (liquidItem.amount <= 0)
			{
				liquidItem.Remove(0f);
			}
		}
	}

	// Token: 0x060024B6 RID: 9398 RVA: 0x000E45A8 File Offset: 0x000E27A8
	protected void UpdateOnFlag()
	{
		base.SetFlag(global::BaseEntity.Flags.On, base.inventory.itemList.Count > 0 && base.inventory.itemList[0].amount > 0, false, true);
	}

	// Token: 0x060024B7 RID: 9399 RVA: 0x000E45E4 File Offset: 0x000E27E4
	public virtual void OpenTap(float duration)
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved5))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved5, true, false, true);
		base.Invoke(new Action(this.ShutTap), duration);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x060024B8 RID: 9400 RVA: 0x000E461C File Offset: 0x000E281C
	public virtual void ShutTap()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved5, false, false, true);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x060024B9 RID: 9401 RVA: 0x000E4634 File Offset: 0x000E2834
	public bool HasLiquidItem()
	{
		return this.GetLiquidItem() != null;
	}

	// Token: 0x060024BA RID: 9402 RVA: 0x000E4640 File Offset: 0x000E2840
	public global::Item GetLiquidItem()
	{
		if (base.inventory == null || base.inventory.itemList.Count == 0)
		{
			return null;
		}
		return base.inventory.itemList[0];
	}

	// Token: 0x060024BB RID: 9403 RVA: 0x000E4670 File Offset: 0x000E2870
	public int GetLiquidCount()
	{
		if (!this.HasLiquidItem())
		{
			return 0;
		}
		return this.GetLiquidItem().amount;
	}

	// Token: 0x060024BC RID: 9404 RVA: 0x000E4688 File Offset: 0x000E2888
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void SVDrink(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.metabolism.CanConsume())
		{
			return;
		}
		if (Interface.CallHook("OnPlayerDrink", rpc.player, this) != null)
		{
			return;
		}
		foreach (global::Item item in base.inventory.itemList)
		{
			global::ItemModConsume component = item.info.GetComponent<global::ItemModConsume>();
			if (!(component == null) && component.CanDoAction(item, rpc.player))
			{
				component.DoAction(item, rpc.player);
				break;
			}
		}
	}

	// Token: 0x060024BD RID: 9405 RVA: 0x000E4734 File Offset: 0x000E2934
	private void UpdatePushLiquidTargets()
	{
		this.pushTargets.Clear();
		if (!this.HasLiquidItem())
		{
			return;
		}
		if (base.IsConnectedTo(this, global::IOEntity.backtracking * 2, false))
		{
			return;
		}
		global::Item liquidItem = this.GetLiquidItem();
		global::LiquidContainer.pushLiquidCheckEntityHash.Clear();
		using (TimeWarning.New("UpdatePushTargets", 0))
		{
			foreach (global::IOEntity.IOSlot ioslot in this.outputs)
			{
				if (ioslot.type == global::IOEntity.IOType.Fluidic)
				{
					global::IOEntity ioentity = ioslot.connectedTo.Get(true);
					if (ioentity != null)
					{
						this.CheckPushLiquid(ioentity, liquidItem, this, global::IOEntity.backtracking * 4, global::LiquidContainer.pushLiquidCheckEntityHash);
					}
				}
			}
		}
		if (this.pushTargets.Count > 0)
		{
			base.InvokeRandomized(this.pushLiquidAction, 0f, this.autofillTickRate, this.autofillTickRate * 0.2f);
		}
	}

	// Token: 0x060024BE RID: 9406 RVA: 0x000E4824 File Offset: 0x000E2A24
	private void PushLiquidThroughOutputs()
	{
		if (this.waterTransferStartTime > 0f)
		{
			return;
		}
		if (!this.HasLiquidItem())
		{
			base.CancelInvoke(this.pushLiquidAction);
			return;
		}
		global::Item liquidItem = this.GetLiquidItem();
		if (this.pushTargets.Count > 0)
		{
			int num = Mathf.Clamp(this.autofillTickAmount, 0, liquidItem.amount) / this.pushTargets.Count;
			if (num == 0 && liquidItem.amount > 0)
			{
				num = liquidItem.amount;
			}
			if (ConVar.Server.waterContainersLeaveWaterBehind && num == liquidItem.amount)
			{
				num--;
			}
			if (num == 0)
			{
				return;
			}
			foreach (global::ContainerIOEntity containerIOEntity in this.pushTargets)
			{
				if (containerIOEntity.inventory == null)
				{
					if (!base.IsInvoking(this.updatePushLiquidTargetsAction))
					{
						base.Invoke(this.updatePushLiquidTargetsAction, 0.1f);
					}
				}
				else if (containerIOEntity.inventory.CanAcceptItem(liquidItem, 0) == global::ItemContainer.CanAcceptResult.CanAccept && (containerIOEntity.inventory.CanAccept(liquidItem) || containerIOEntity.inventory.FindItemByItemID(liquidItem.info.itemid) != null))
				{
					int num2 = Mathf.Clamp(num, 0, containerIOEntity.inventory.GetMaxTransferAmount(liquidItem.info));
					containerIOEntity.inventory.AddItem(liquidItem.info, num2, 0UL, global::ItemContainer.LimitStack.Existing);
					liquidItem.amount -= num2;
					liquidItem.MarkDirty();
					if (liquidItem.amount <= 0)
					{
						break;
					}
				}
			}
		}
		if (liquidItem.amount <= 0 || this.pushTargets.Count == 0)
		{
			if (liquidItem.amount <= 0)
			{
				liquidItem.Remove(0f);
			}
			base.CancelInvoke(this.pushLiquidAction);
		}
	}

	// Token: 0x060024BF RID: 9407 RVA: 0x000E49EC File Offset: 0x000E2BEC
	private void CheckPushLiquid(global::IOEntity connected, global::Item ourFuel, global::IOEntity fromSource, int depth, HashSet<global::IOEntity> checkEntities)
	{
		if (depth <= 0 || ourFuel.amount <= 0)
		{
			return;
		}
		Vector3 zero = Vector3.zero;
		global::IOEntity ioentity = connected.FindGravitySource(ref zero, global::IOEntity.backtracking * 2, true);
		if (ioentity != null && !connected.AllowLiquidPassthrough(ioentity, zero, false))
		{
			return;
		}
		if (connected == this || this.ConsiderConnectedTo(connected))
		{
			return;
		}
		global::ContainerIOEntity containerIOEntity = connected as global::ContainerIOEntity;
		if (containerIOEntity != null && !this.pushTargets.Contains(containerIOEntity) && containerIOEntity.inventory.CanAcceptItem(ourFuel, 0) == global::ItemContainer.CanAcceptResult.CanAccept)
		{
			this.pushTargets.Add(containerIOEntity);
			return;
		}
		foreach (global::IOEntity.IOSlot ioslot in connected.outputs)
		{
			global::IOEntity ioentity2 = ioslot.connectedTo.Get(true);
			if (ioentity2 != null && ioentity2 != fromSource && checkEntities.Add(ioentity2))
			{
				Vector3 sourceWorldPosition = connected.transform.TransformPoint(ioslot.handlePosition);
				if (ioentity2.AllowLiquidPassthrough(fromSource, sourceWorldPosition, false))
				{
					this.CheckPushLiquid(ioentity2, ourFuel, fromSource, depth - 1, checkEntities);
					if (this.pushTargets.Count >= 12)
					{
						return;
					}
				}
			}
		}
	}

	// Token: 0x060024C0 RID: 9408 RVA: 0x000E4B10 File Offset: 0x000E2D10
	public void SetConnectedTo(global::IOEntity entity)
	{
		this.considerConnectedTo = entity;
	}

	// Token: 0x060024C1 RID: 9409 RVA: 0x000E4B1C File Offset: 0x000E2D1C
	protected override bool ConsiderConnectedTo(global::IOEntity entity)
	{
		return entity == this.considerConnectedTo;
	}

	// Token: 0x04001314 RID: 4884
	public global::ItemDefinition defaultLiquid;

	// Token: 0x04001315 RID: 4885
	public int startingAmount;

	// Token: 0x04001316 RID: 4886
	public bool autofillOutputs;

	// Token: 0x04001317 RID: 4887
	public float autofillTickRate = 2f;

	// Token: 0x04001318 RID: 4888
	public int autofillTickAmount = 2;

	// Token: 0x04001319 RID: 4889
	public int maxOutputFlow = 6;

	// Token: 0x0400131A RID: 4890
	public global::ItemDefinition[] ValidItems;

	// Token: 0x0400131B RID: 4891
	private int currentDrainAmount;

	// Token: 0x0400131C RID: 4892
	private HashSet<global::IOEntity> connectedList = new HashSet<global::IOEntity>();

	// Token: 0x0400131D RID: 4893
	private HashSet<global::ContainerIOEntity> pushTargets = new HashSet<global::ContainerIOEntity>();

	// Token: 0x0400131E RID: 4894
	private const int maxPushTargets = 12;

	// Token: 0x0400131F RID: 4895
	private global::IOEntity considerConnectedTo;

	// Token: 0x04001320 RID: 4896
	private Action updateDrainAmountAction;

	// Token: 0x04001321 RID: 4897
	private Action updatePushLiquidTargetsAction;

	// Token: 0x04001322 RID: 4898
	private Action pushLiquidAction;

	// Token: 0x04001323 RID: 4899
	private Action deductFuelAction;

	// Token: 0x04001324 RID: 4900
	private TimeUntil waterTransferStartTime;

	// Token: 0x04001325 RID: 4901
	private float lastOutputDrainUpdate;

	// Token: 0x04001326 RID: 4902
	private static HashSet<global::IOEntity> pushLiquidCheckEntityHash = new HashSet<global::IOEntity>();
}
