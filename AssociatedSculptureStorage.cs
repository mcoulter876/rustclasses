using System;
using Facepunch;
using ProtoBuf;

// Token: 0x02000914 RID: 2324
public class AssociatedSculptureStorage : global::BaseEntity
{
	// Token: 0x06004D3B RID: 19771 RVA: 0x001C0674 File Offset: 0x001BE874
	public void InitFromSculpture(uint crc, NetworkableId id)
	{
		this.Crc = crc;
		global::FileStorage.server.ReassignEntityId(id, this.net.ID);
	}

	// Token: 0x06004D3C RID: 19772 RVA: 0x001C0694 File Offset: 0x001BE894
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.baseSculpture = Pool.Get<ProtoBuf.BaseSculpture>();
		info.msg.baseSculpture.crc = this.Crc;
	}

	// Token: 0x06004D3D RID: 19773 RVA: 0x001C06C4 File Offset: 0x001BE8C4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		ProtoBuf.BaseSculpture baseSculpture = info.msg.baseSculpture;
		this.Crc = ((baseSculpture != null) ? baseSculpture.crc : uint.MaxValue);
	}

	// Token: 0x04003A74 RID: 14964
	public uint Crc;
}
