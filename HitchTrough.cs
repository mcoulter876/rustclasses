using System;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;

// Token: 0x0200035B RID: 859
public class HitchTrough : global::StorageContainer
{
	// Token: 0x06003478 RID: 13432 RVA: 0x0014FDE0 File Offset: 0x0014DFE0
	public override void PostServerLoad()
	{
		foreach (global::HitchTrough.HitchSpot hitchSpot in this.hitchSpots)
		{
			this.AttemptToHitch(hitchSpot.GetHitchable(true), hitchSpot);
		}
	}

	// Token: 0x06003479 RID: 13433 RVA: 0x0014FE18 File Offset: 0x0014E018
	public override void DestroyShared()
	{
		if (base.isServer)
		{
			this.UnHitchAll();
		}
		base.DestroyShared();
	}

	// Token: 0x0600347A RID: 13434 RVA: 0x0014FE30 File Offset: 0x0014E030
	public global::Item GetFoodItem()
	{
		foreach (global::Item item in base.inventory.itemList)
		{
			if (item.info.category == global::ItemCategory.Food && item.info.GetComponent<global::ItemModConsumable>())
			{
				return item;
			}
		}
		return null;
	}

	// Token: 0x0600347B RID: 13435 RVA: 0x0014FEA8 File Offset: 0x0014E0A8
	public bool HasSpace()
	{
		global::HitchTrough.HitchSpot[] array = this.hitchSpots;
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].IsOccupied(true))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600347C RID: 13436 RVA: 0x0014FED8 File Offset: 0x0014E0D8
	public bool IsValidHitchPosition(Vector3 pos)
	{
		return this.GetClosestSpot(pos, false, 1f) != null;
	}

	// Token: 0x0600347D RID: 13437 RVA: 0x0014FEEC File Offset: 0x0014E0EC
	public bool AttemptToHitch(global::HitchTrough.IHitchable hitchable, global::HitchTrough.HitchSpot spot = null)
	{
		if (hitchable == null)
		{
			return false;
		}
		if (spot == null)
		{
			global::BaseEntity baseEntity = hitchable as global::BaseEntity;
			if (baseEntity != null)
			{
				spot = this.GetClosestSpot(baseEntity.transform.position, false, -1f);
			}
		}
		if (spot == null)
		{
			return false;
		}
		object obj = Interface.CallHook("OnHorseHitch", hitchable, spot);
		if (obj is bool)
		{
			return (bool)obj;
		}
		spot.SetOccupiedBy(hitchable);
		hitchable.SetHitch(this, spot);
		return true;
	}

	// Token: 0x0600347E RID: 13438 RVA: 0x0014FF5C File Offset: 0x0014E15C
	public global::HitchTrough.HitchSpot GetClosestSpot(Vector3 testPos, bool includeOccupied = false, float maxRadius = -1f)
	{
		float num = 10000f;
		global::HitchTrough.HitchSpot result = null;
		for (int i = 0; i < this.hitchSpots.Length; i++)
		{
			float num2 = Vector3.Distance(testPos, this.hitchSpots[i].tr.position);
			if (num2 < num && (maxRadius == -1f || num2 <= maxRadius) && (includeOccupied || !this.hitchSpots[i].IsOccupied(true)))
			{
				num = num2;
				result = this.hitchSpots[i];
			}
		}
		return result;
	}

	// Token: 0x0600347F RID: 13439 RVA: 0x0014FFCC File Offset: 0x0014E1CC
	public void UnHitch(global::HitchTrough.IHitchable hitchable)
	{
		foreach (global::HitchTrough.HitchSpot hitchSpot in this.hitchSpots)
		{
			if (hitchSpot.GetHitchable(base.isServer) == hitchable)
			{
				if (Interface.CallHook("OnHorseUnhitch", hitchable, hitchSpot) != null)
				{
					return;
				}
				hitchSpot.SetOccupiedBy(null);
				hitchable.SetHitch(null, null);
			}
		}
	}

	// Token: 0x06003480 RID: 13440 RVA: 0x00150020 File Offset: 0x0014E220
	public void UnHitchAll()
	{
		global::HitchTrough.HitchSpot[] array = this.hitchSpots;
		for (int i = 0; i < array.Length; i++)
		{
			global::HitchTrough.IHitchable hitchable = array[i].GetHitchable(true);
			if (hitchable != null)
			{
				this.UnHitch(hitchable);
			}
		}
	}

	// Token: 0x06003481 RID: 13441 RVA: 0x00150058 File Offset: 0x0014E258
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.ioEntity = Pool.Get<ProtoBuf.IOEntity>();
		info.msg.ioEntity.genericEntRef1 = this.hitchSpots[0].hitchableEntRef.uid;
		info.msg.ioEntity.genericEntRef2 = this.hitchSpots[1].hitchableEntRef.uid;
	}

	// Token: 0x06003482 RID: 13442 RVA: 0x001500C0 File Offset: 0x0014E2C0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.hitchSpots[0].hitchableEntRef.uid = info.msg.ioEntity.genericEntRef1;
			this.hitchSpots[1].hitchableEntRef.uid = info.msg.ioEntity.genericEntRef2;
		}
	}

	// Token: 0x04001F56 RID: 8022
	public global::HitchTrough.HitchSpot[] hitchSpots;

	// Token: 0x04001F57 RID: 8023
	public float caloriesToDecaySeconds = 36f;

	// Token: 0x0200035C RID: 860
	[Serializable]
	public class HitchSpot
	{
		// Token: 0x06003484 RID: 13444 RVA: 0x0015013C File Offset: 0x0014E33C
		public global::HitchTrough.IHitchable GetHitchable(bool isServer = true)
		{
			return this.hitchableEntRef.Get(isServer) as global::HitchTrough.IHitchable;
		}

		// Token: 0x06003485 RID: 13445 RVA: 0x00150150 File Offset: 0x0014E350
		public bool IsOccupied(bool isServer = true)
		{
			return this.hitchableEntRef.IsValid(isServer);
		}

		// Token: 0x06003486 RID: 13446 RVA: 0x00150160 File Offset: 0x0014E360
		public void SetOccupiedBy(global::HitchTrough.IHitchable hitchable)
		{
			if (hitchable == null)
			{
				this.hitchableEntRef.Set(null);
				return;
			}
			global::BaseEntity baseEntity = hitchable as global::BaseEntity;
			if (baseEntity != null)
			{
				this.hitchableEntRef.Set(baseEntity);
			}
		}

		// Token: 0x04001F58 RID: 8024
		public global::HitchTrough owner;

		// Token: 0x04001F59 RID: 8025
		public Transform tr;

		// Token: 0x04001F5A RID: 8026
		public global::EntityRef hitchableEntRef;
	}

	// Token: 0x0200035D RID: 861
	public interface IHitchable
	{
		// Token: 0x06003488 RID: 13448
		void SetHitch(global::HitchTrough hitch, global::HitchTrough.HitchSpot spot);
	}
}
