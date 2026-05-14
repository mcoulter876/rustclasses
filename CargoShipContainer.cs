using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000CD2 RID: 3282
public class CargoShipContainer : global::BaseEntity
{
	// Token: 0x06005DD7 RID: 24023 RVA: 0x002130D4 File Offset: 0x002112D4
	public override float AntiHackVelocity()
	{
		return 1f;
	}

	// Token: 0x06005DD8 RID: 24024 RVA: 0x002130DC File Offset: 0x002112DC
	public override void PreInitShared()
	{
		base.PreInitShared();
		this.AssignVariant();
	}

	// Token: 0x06005DD9 RID: 24025 RVA: 0x002130EC File Offset: 0x002112EC
	public override void ServerInit()
	{
		base.ServerInit();
		this.UpdateDressingVariant();
	}

	// Token: 0x06005DDA RID: 24026 RVA: 0x002130FC File Offset: 0x002112FC
	public override void PostMapEntitySpawn()
	{
		base.PostMapEntitySpawn();
		this.UpdateDressingVariant();
	}

	// Token: 0x06005DDB RID: 24027 RVA: 0x0021310C File Offset: 0x0021130C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.cargoShipContainer = Pool.Get<ProtoBuf.CargoShipContainer>();
		info.msg.cargoShipContainer.dressingVariant = this.dressingVariant;
	}

	// Token: 0x06005DDC RID: 24028 RVA: 0x0021313C File Offset: 0x0021133C
	private void AssignVariant()
	{
		this.dressingVariant = UnityEngine.Random.Range(0, this.DressingVariants.Length);
	}

	// Token: 0x06005DDD RID: 24029 RVA: 0x00213154 File Offset: 0x00211354
	public void ToggleHurtCollider(bool state)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, state, false, true);
	}

	// Token: 0x06005DDE RID: 24030 RVA: 0x00213164 File Offset: 0x00211364
	public void SetTargeted(bool state)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved2, state, false, true);
	}

	// Token: 0x06005DDF RID: 24031 RVA: 0x00213174 File Offset: 0x00211374
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.cargoShipContainer != null)
		{
			this.dressingVariant = info.msg.cargoShipContainer.dressingVariant;
		}
		this.UpdateDressingVariant();
	}

	// Token: 0x06005DE0 RID: 24032 RVA: 0x002131A8 File Offset: 0x002113A8
	private void UpdateDressingVariant()
	{
		for (int i = 0; i < this.DressingVariants.Length; i++)
		{
			this.DressingVariants[i].SetActive(this.dressingVariant == i);
		}
	}

	// Token: 0x04004C83 RID: 19587
	public GameObject[] DressingVariants;

	// Token: 0x04004C84 RID: 19588
	public const global::BaseEntity.Flags Descending = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04004C85 RID: 19589
	public const global::BaseEntity.Flags Targeted = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04004C86 RID: 19590
	private int dressingVariant;
}
