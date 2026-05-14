using System;
using Facepunch;
using ProtoBuf;

// Token: 0x02000442 RID: 1090
public class VehicleVendor : global::NPCTalking
{
	// Token: 0x0600380D RID: 14349 RVA: 0x0015FD7C File Offset: 0x0015DF7C
	public global::VehicleSpawner GetVehicleSpawner()
	{
		if (!this.spawnerRef.IsValid(base.isServer))
		{
			return null;
		}
		return this.spawnerRef.Get(base.isServer).GetComponent<global::VehicleSpawner>();
	}

	// Token: 0x0600380E RID: 14350 RVA: 0x0015FDAC File Offset: 0x0015DFAC
	public override void UpdateFlags()
	{
		base.UpdateFlags();
		global::VehicleSpawner vehicleSpawner = this.GetVehicleSpawner();
		bool b = vehicleSpawner != null && vehicleSpawner.IsPadOccupied();
		base.SetFlag(global::BaseEntity.Flags.Reserved1, b, false, true);
	}

	// Token: 0x0600380F RID: 14351 RVA: 0x0015FDE8 File Offset: 0x0015DFE8
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.spawnerRef.IsValid(true) && this.vehicleSpawner == null)
		{
			this.vehicleSpawner = this.GetVehicleSpawner();
			return;
		}
		if (this.vehicleSpawner != null && !this.spawnerRef.IsValid(true))
		{
			this.spawnerRef.Set(this.vehicleSpawner);
		}
	}

	// Token: 0x06003810 RID: 14352 RVA: 0x0015FE54 File Offset: 0x0015E054
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.vehicleVendor = Pool.Get<ProtoBuf.VehicleVendor>();
		info.msg.vehicleVendor.spawnerRef = this.spawnerRef.uid;
	}

	// Token: 0x06003811 RID: 14353 RVA: 0x0015FE88 File Offset: 0x0015E088
	public override global::ConversationData GetConversationFor(global::BasePlayer player)
	{
		return this.conversations[0];
	}

	// Token: 0x06003812 RID: 14354 RVA: 0x0015FE94 File Offset: 0x0015E094
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
	}

	// Token: 0x06003813 RID: 14355 RVA: 0x0015FEA0 File Offset: 0x0015E0A0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.vehicleVendor != null)
		{
			this.spawnerRef.id_cached = info.msg.vehicleVendor.spawnerRef;
		}
	}

	// Token: 0x040023F1 RID: 9201
	public global::EntityRef spawnerRef;

	// Token: 0x040023F2 RID: 9202
	public global::VehicleSpawner vehicleSpawner;
}
