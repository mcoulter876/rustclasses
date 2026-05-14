using System;
using Facepunch;
using ProtoBuf;

// Token: 0x02000990 RID: 2448
public class HorseCorpse : global::LootableCorpse
{
	// Token: 0x17000600 RID: 1536
	// (get) Token: 0x06004FCA RID: 20426 RVA: 0x001CE6D8 File Offset: 0x001CC8D8
	public override string playerName
	{
		get
		{
			return this.lootPanelTitle.translated;
		}
	}

	// Token: 0x06004FCB RID: 20427 RVA: 0x001CE6E8 File Offset: 0x001CC8E8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.horse = Pool.Get<Horse>();
		info.msg.horse.breedIndex = this.breedIndex;
	}

	// Token: 0x06004FCC RID: 20428 RVA: 0x001CE718 File Offset: 0x001CC918
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.horse != null)
		{
			this.breedIndex = info.msg.horse.breedIndex;
		}
	}

	// Token: 0x04003D97 RID: 15767
	public int breedIndex;

	// Token: 0x04003D98 RID: 15768
	public Translate.Phrase lootPanelTitle;
}
