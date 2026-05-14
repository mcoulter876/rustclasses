using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000406 RID: 1030
public class PaddlingPool : global::LiquidContainer, global::ISplashable
{
	// Token: 0x060036EF RID: 14063 RVA: 0x0015AC78 File Offset: 0x00158E78
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		float normalisedFillLevel = this.GetNormalisedFillLevel();
		base.SetFlag(global::BaseEntity.Flags.Reserved4, normalisedFillLevel >= 1f, false, true);
		this.UpdatePoolFillAmount(normalisedFillLevel);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060036F0 RID: 14064 RVA: 0x0015ACBC File Offset: 0x00158EBC
	protected override void OnInventoryDirty()
	{
		base.OnInventoryDirty();
		float normalisedFillLevel = this.GetNormalisedFillLevel();
		this.UpdatePoolFillAmount(normalisedFillLevel);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060036F1 RID: 14065 RVA: 0x0015ACE4 File Offset: 0x00158EE4
	public bool WantsSplash(global::ItemDefinition splashType, int amount)
	{
		if (base.IsDestroyed)
		{
			return false;
		}
		if (!base.HasFlag(global::BaseEntity.Flags.Reserved4) && splashType != null)
		{
			for (int i = 0; i < this.ValidItems.Length; i++)
			{
				if (this.ValidItems[i] != null && this.ValidItems[i].itemid == splashType.itemid)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060036F2 RID: 14066 RVA: 0x0015AD4C File Offset: 0x00158F4C
	public int DoSplash(global::ItemDefinition splashType, int amount)
	{
		int amount2 = Mathf.Clamp(Mathf.RoundToInt((float)amount * 0.66f), 1, amount);
		base.inventory.AddItem(splashType, amount2, 0UL, global::ItemContainer.LimitStack.Existing);
		return amount;
	}

	// Token: 0x060036F3 RID: 14067 RVA: 0x0015AD80 File Offset: 0x00158F80
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.WaterPool = Pool.Get<WaterPool>();
		info.msg.WaterPool.fillAmount = this.GetNormalisedFillLevel();
	}

	// Token: 0x060036F4 RID: 14068 RVA: 0x0015ADB0 File Offset: 0x00158FB0
	private float GetNormalisedFillLevel()
	{
		if (base.inventory.itemList.Count <= 0 || base.inventory.itemList[0] == null)
		{
			return 0f;
		}
		return (float)base.inventory.itemList[0].amount / (float)this.maxStackSize;
	}

	// Token: 0x060036F5 RID: 14069 RVA: 0x0015AE08 File Offset: 0x00159008
	public override void ServerInit()
	{
		base.ServerInit();
		global::SplashableStaticGrid.RegisterSplashable(this);
	}

	// Token: 0x060036F6 RID: 14070 RVA: 0x0015AE18 File Offset: 0x00159018
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::SplashableStaticGrid.DeregisterSplashable(this);
	}

	// Token: 0x060036F7 RID: 14071 RVA: 0x0015AE28 File Offset: 0x00159028
	private void UpdatePoolFillAmount(float normalisedAmount)
	{
		this.poolWaterVisual.gameObject.SetActive(normalisedAmount > 0f);
		this.waterVolume.waterEnabled = (normalisedAmount > 0f);
		float y = Mathf.Lerp(this.minimumWaterHeight, this.maximumWaterHeight, normalisedAmount);
		Vector3 localPosition = this.poolWaterVolume.localPosition;
		localPosition.y = y;
		this.poolWaterVolume.localPosition = localPosition;
		if (this.alignWaterUp)
		{
			this.poolWaterVolume.up = Vector3.up;
		}
		if (normalisedAmount > 0f && this.lastFillAmount < normalisedAmount && this.waterVolume.entityContents != null)
		{
			foreach (global::BaseEntity baseEntity in this.waterVolume.entityContents)
			{
				global::IPoolVehicle poolVehicle = baseEntity as global::IPoolVehicle;
				if (poolVehicle != null)
				{
					poolVehicle.WakeUp();
				}
			}
		}
		this.lastFillAmount = normalisedAmount;
	}

	// Token: 0x060036F8 RID: 14072 RVA: 0x0015AF24 File Offset: 0x00159124
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x060036F9 RID: 14073 RVA: 0x0015AF28 File Offset: 0x00159128
	public override void DestroyShared()
	{
		base.DestroyShared();
		if (base.isServer)
		{
			using (PooledList<global::BaseEntity> pooledList = Pool.Get<PooledList<global::BaseEntity>>())
			{
				OBB bounds = this.WorldSpaceBounds();
				bounds.extents.y = bounds.extents.y + 0.2f;
				global::Vis.Entities<global::BaseEntity>(bounds, pooledList, 32768, QueryTriggerInteraction.Collide);
				foreach (global::BaseEntity baseEntity in pooledList)
				{
					global::IPoolVehicle poolVehicle = baseEntity as global::IPoolVehicle;
					if (poolVehicle != null)
					{
						poolVehicle.OnPoolDestroyed();
					}
				}
			}
		}
	}

	// Token: 0x040022D1 RID: 8913
	public const global::BaseEntity.Flags FilledUp = global::BaseEntity.Flags.Reserved4;

	// Token: 0x040022D2 RID: 8914
	public Transform poolWaterVolume;

	// Token: 0x040022D3 RID: 8915
	public GameObject poolWaterVisual;

	// Token: 0x040022D4 RID: 8916
	public float minimumWaterHeight;

	// Token: 0x040022D5 RID: 8917
	public float maximumWaterHeight = 1f;

	// Token: 0x040022D6 RID: 8918
	public global::WaterVolume waterVolume;

	// Token: 0x040022D7 RID: 8919
	public bool alignWaterUp = true;

	// Token: 0x040022D8 RID: 8920
	public global::GameObjectRef destroyedWithWaterEffect;

	// Token: 0x040022D9 RID: 8921
	public Transform destroyedWithWaterEffectPos;

	// Token: 0x040022DA RID: 8922
	public Collider requireLookAt;

	// Token: 0x040022DB RID: 8923
	private float lastFillAmount = -1f;
}
