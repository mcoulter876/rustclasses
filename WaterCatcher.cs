using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000820 RID: 2080
public class WaterCatcher : global::LiquidContainer
{
	// Token: 0x0600488A RID: 18570 RVA: 0x001AAC2C File Offset: 0x001A8E2C
	public override void ServerInit()
	{
		base.ServerInit();
		this.AddResource(1);
		base.InvokeRandomized(new Action(this.CollectWater), 60f, 60f, 6f);
	}

	// Token: 0x0600488B RID: 18571 RVA: 0x001AAC5C File Offset: 0x001A8E5C
	public void CollectWater()
	{
		if (this.IsFull())
		{
			return;
		}
		if (Interface.CallHook("OnWaterCollect", this) != null)
		{
			return;
		}
		float num = this.collectionRates.baseRate;
		num += global::Climate.GetFog(base.transform.position) * this.collectionRates.fogRate;
		if (global::WaterCatcher.TestIsOutside(base.transform, this.rainTestPosition, this.rainTestSize, 256f))
		{
			num += global::Climate.GetRain(base.transform.position) * this.collectionRates.rainRate;
			num += global::Climate.GetSnow(base.transform.position) * this.collectionRates.snowRate;
		}
		this.AddResource(Mathf.CeilToInt(this.maxItemToCreate * num));
	}

	// Token: 0x0600488C RID: 18572 RVA: 0x001AAD1C File Offset: 0x001A8F1C
	public bool IsFull()
	{
		return base.inventory.itemList.Count != 0 && base.inventory.itemList[0].amount >= base.inventory.maxStackSize;
	}

	// Token: 0x0600488D RID: 18573 RVA: 0x001AAD58 File Offset: 0x001A8F58
	public static bool TestIsOutside(Transform t, Vector3 testPositionOffset, float testSize, float testDistance)
	{
		return !Physics.SphereCast(new Ray(t.localToWorldMatrix.MultiplyPoint3x4(testPositionOffset), Vector3.up), testSize, testDistance, 161546513);
	}

	// Token: 0x0600488E RID: 18574 RVA: 0x001AAD90 File Offset: 0x001A8F90
	public void AddResource(int iAmount)
	{
		if (this.outputs.Length != 0)
		{
			global::IOEntity ioentity = this.CheckPushLiquid(this.outputs[0].connectedTo.Get(true), iAmount, this, global::IOEntity.backtracking * 2);
			if (ioentity != null)
			{
				global::LiquidContainer liquidContainer = ioentity as global::LiquidContainer;
				if (liquidContainer != null)
				{
					liquidContainer.inventory.AddItem(this.itemToCreate, iAmount, 0UL, global::ItemContainer.LimitStack.Existing);
					return;
				}
			}
		}
		base.inventory.AddItem(this.itemToCreate, iAmount, 0UL, global::ItemContainer.LimitStack.Existing);
		base.UpdateOnFlag();
	}

	// Token: 0x0600488F RID: 18575 RVA: 0x001AAE10 File Offset: 0x001A9010
	private global::IOEntity CheckPushLiquid(global::IOEntity connected, int amount, global::IOEntity fromSource, int depth)
	{
		if (depth <= 0 || this.itemToCreate == null)
		{
			return null;
		}
		if (connected == null)
		{
			return null;
		}
		Vector3 zero = Vector3.zero;
		global::IOEntity ioentity = connected.FindGravitySource(ref zero, global::IOEntity.backtracking, true);
		if (ioentity != null && !connected.AllowLiquidPassthrough(ioentity, zero, false))
		{
			return null;
		}
		if (connected == this || this.ConsiderConnectedTo(connected))
		{
			return null;
		}
		if (connected.prefabID == 2150367216U)
		{
			return null;
		}
		foreach (global::IOEntity.IOSlot ioslot in connected.outputs)
		{
			global::IOEntity ioentity2 = ioslot.connectedTo.Get(true);
			Vector3 sourceWorldPosition = connected.transform.TransformPoint(ioslot.handlePosition);
			if (ioentity2 != null && ioentity2 != fromSource && ioentity2.AllowLiquidPassthrough(connected, sourceWorldPosition, false))
			{
				global::IOEntity ioentity3 = this.CheckPushLiquid(ioentity2, amount, fromSource, depth - 1);
				if (ioentity3 != null)
				{
					return ioentity3;
				}
			}
		}
		global::LiquidContainer liquidContainer = connected as global::LiquidContainer;
		if (liquidContainer != null && liquidContainer.inventory != null && liquidContainer.inventory.GetAmount(this.itemToCreate.itemid, false) + amount < liquidContainer.maxStackSize)
		{
			return connected;
		}
		return null;
	}

	// Token: 0x040034E7 RID: 13543
	[Header("Water Catcher")]
	public global::ItemDefinition itemToCreate;

	// Token: 0x040034E8 RID: 13544
	public global::WaterCatcherCollectRate collectionRates;

	// Token: 0x040034E9 RID: 13545
	public float maxItemToCreate = 10f;

	// Token: 0x040034EA RID: 13546
	[Header("Outside Test")]
	public Vector3 rainTestPosition = new Vector3(0f, 1f, 0f);

	// Token: 0x040034EB RID: 13547
	public float rainTestSize = 1f;

	// Token: 0x040034EC RID: 13548
	public const float collectInterval = 60f;
}
