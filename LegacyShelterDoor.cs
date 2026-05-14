using System;
using Rust;

// Token: 0x02000321 RID: 801
public class LegacyShelterDoor : global::Door
{
	// Token: 0x06003351 RID: 13137 RVA: 0x0014AFAC File Offset: 0x001491AC
	public void SetupDoor(global::LegacyShelter shelter)
	{
		this.shelter = shelter;
	}

	// Token: 0x06003352 RID: 13138 RVA: 0x0014AFB8 File Offset: 0x001491B8
	public override void DecayTick()
	{
	}

	// Token: 0x06003353 RID: 13139 RVA: 0x0014AFBC File Offset: 0x001491BC
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (Application.isLoadingSave && child.prefabID == this.includedLockPrefab.GetEntity().prefabID && child.IsValid())
		{
			global::BaseLock baseLock = (global::BaseLock)child;
			if (baseLock != null)
			{
				baseLock.CanRemove = false;
			}
		}
	}

	// Token: 0x06003354 RID: 13140 RVA: 0x0014B010 File Offset: 0x00149210
	protected override void OnPlayerOpenedDoor(global::BasePlayer p)
	{
		base.OnPlayerOpenedDoor(p);
		if (this.shelter != null)
		{
			this.shelter.HasInteracted();
		}
	}

	// Token: 0x06003355 RID: 13141 RVA: 0x0014B034 File Offset: 0x00149234
	public override void OnRepair()
	{
		base.OnRepair();
		this.UpdateShelterHp();
	}

	// Token: 0x06003356 RID: 13142 RVA: 0x0014B044 File Offset: 0x00149244
	public override void OnRepairFinished(global::BasePlayer player)
	{
		base.OnRepairFinished(player);
		this.UpdateShelterHp();
	}

	// Token: 0x06003357 RID: 13143 RVA: 0x0014B054 File Offset: 0x00149254
	public override void Hurt(global::HitInfo info)
	{
		if (base.HasParent() && this.shelter != null)
		{
			this.shelter.ProtectedHurt(info);
		}
	}

	// Token: 0x06003358 RID: 13144 RVA: 0x0014B078 File Offset: 0x00149278
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		if (this.shelter != null && !this.shelter.IsDead())
		{
			this.shelter.Die(null);
		}
	}

	// Token: 0x06003359 RID: 13145 RVA: 0x0014B0A8 File Offset: 0x001492A8
	public void ProtectedHurt(global::HitInfo info)
	{
		info.HitEntity = this;
		base.Hurt(info);
	}

	// Token: 0x0600335A RID: 13146 RVA: 0x0014B0B8 File Offset: 0x001492B8
	private void UpdateShelterHp()
	{
		if (base.HasParent() && this.shelter != null)
		{
			this.shelter.SetHealth(base.health);
		}
	}

	// Token: 0x04001E38 RID: 7736
	public global::GameObjectRef includedLockPrefab;

	// Token: 0x04001E39 RID: 7737
	private global::LegacyShelter shelter;
}
