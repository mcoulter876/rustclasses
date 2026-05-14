using System;
using Facepunch;
using ProtoBuf;

// Token: 0x0200087E RID: 2174
public class CardGamePlayerStorage : global::StorageContainer
{
	// Token: 0x06004A05 RID: 18949 RVA: 0x001B01D8 File Offset: 0x001AE3D8
	public global::BaseCardGameEntity GetCardGameEntity()
	{
		global::BaseEntity baseEntity = this.cardTableRef.Get(base.isServer);
		if (baseEntity != null && baseEntity.IsValid())
		{
			return baseEntity as global::BaseCardGameEntity;
		}
		return null;
	}

	// Token: 0x06004A06 RID: 18950 RVA: 0x001B0210 File Offset: 0x001AE410
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.simpleUID != null)
		{
			this.cardTableRef.uid = info.msg.simpleUID.uid;
		}
	}

	// Token: 0x06004A07 RID: 18951 RVA: 0x001B0244 File Offset: 0x001AE444
	protected override void OnInventoryDirty()
	{
		base.OnInventoryDirty();
		global::BaseCardGameEntity cardGameEntity = this.GetCardGameEntity();
		if (cardGameEntity != null)
		{
			cardGameEntity.PlayerStorageChanged();
		}
	}

	// Token: 0x06004A08 RID: 18952 RVA: 0x001B0270 File Offset: 0x001AE470
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.simpleUID = Pool.Get<SimpleUID>();
		info.msg.simpleUID.uid = this.cardTableRef.uid;
	}

	// Token: 0x06004A09 RID: 18953 RVA: 0x001B02A4 File Offset: 0x001AE4A4
	public void SetCardTable(global::BaseCardGameEntity cardGameEntity)
	{
		this.cardTableRef.Set(cardGameEntity);
	}

	// Token: 0x0400365C RID: 13916
	private global::EntityRef cardTableRef;
}
