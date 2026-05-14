using System;
using System.Collections.Generic;
using Facepunch;
using Oxide.Core;
using ProtoBuf;

// Token: 0x0200081C RID: 2076
public class SignContent : global::ImageStorageEntity, global::IUGCBrowserEntity
{
	// Token: 0x1700056D RID: 1389
	// (get) Token: 0x06004876 RID: 18550 RVA: 0x001AA77C File Offset: 0x001A897C
	protected override uint CrcToLoad
	{
		get
		{
			return this.textureIDs[0];
		}
	}

	// Token: 0x1700056E RID: 1390
	// (get) Token: 0x06004877 RID: 18551 RVA: 0x001AA788 File Offset: 0x001A8988
	protected override global::FileStorage.Type StorageType
	{
		get
		{
			return global::FileStorage.Type.png;
		}
	}

	// Token: 0x1700056F RID: 1391
	// (get) Token: 0x06004878 RID: 18552 RVA: 0x001AA78C File Offset: 0x001A898C
	public global::UGCType ContentType
	{
		get
		{
			return global::UGCType.ImagePng;
		}
	}

	// Token: 0x06004879 RID: 18553 RVA: 0x001AA790 File Offset: 0x001A8990
	public void CopyInfoFromSign(global::ISignage s, global::IUGCBrowserEntity b)
	{
		uint[] textureCRCs = s.GetTextureCRCs();
		this.textureIDs = new uint[textureCRCs.Length];
		textureCRCs.CopyTo(this.textureIDs, 0);
		this.editHistory.Clear();
		foreach (ulong item in b.EditingHistory)
		{
			this.editHistory.Add(item);
		}
		global::FileStorage.server.ReassignEntityId(s.NetworkID, this.net.ID);
	}

	// Token: 0x0600487A RID: 18554 RVA: 0x001AA830 File Offset: 0x001A8A30
	public void CopyInfoToSign(global::ISignage s, global::IUGCBrowserEntity b)
	{
		global::FileStorage.server.ReassignEntityId(this.net.ID, s.NetworkID);
		s.SetTextureCRCs(this.textureIDs);
		b.EditingHistory.Clear();
		foreach (ulong item in this.editHistory)
		{
			b.EditingHistory.Add(item);
		}
		Interface.CallHook("OnSignContentCopied", this, s, b);
	}

	// Token: 0x0600487B RID: 18555 RVA: 0x001AA8C8 File Offset: 0x001A8AC8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.paintableSign == null)
		{
			info.msg.paintableSign = Pool.Get<PaintableSign>();
		}
		info.msg.paintableSign.crcs = Pool.Get<List<uint>>();
		foreach (uint item in this.textureIDs)
		{
			info.msg.paintableSign.crcs.Add(item);
		}
	}

	// Token: 0x0600487C RID: 18556 RVA: 0x001AA940 File Offset: 0x001A8B40
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::FileStorage.server.RemoveAllByEntity(this.net.ID);
	}

	// Token: 0x0600487D RID: 18557 RVA: 0x001AA960 File Offset: 0x001A8B60
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.paintableSign != null)
		{
			this.textureIDs = new uint[info.msg.paintableSign.crcs.Count];
			for (int i = 0; i < info.msg.paintableSign.crcs.Count; i++)
			{
				this.textureIDs[i] = info.msg.paintableSign.crcs[i];
			}
		}
	}

	// Token: 0x17000570 RID: 1392
	// (get) Token: 0x0600487E RID: 18558 RVA: 0x001AA9E0 File Offset: 0x001A8BE0
	public uint[] GetContentCRCs
	{
		get
		{
			return this.textureIDs;
		}
	}

	// Token: 0x0600487F RID: 18559 RVA: 0x001AA9E8 File Offset: 0x001A8BE8
	public void ClearContent()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x17000571 RID: 1393
	// (get) Token: 0x06004880 RID: 18560 RVA: 0x001AA9F4 File Offset: 0x001A8BF4
	public global::FileStorage.Type FileType
	{
		get
		{
			return this.StorageType;
		}
	}

	// Token: 0x17000572 RID: 1394
	// (get) Token: 0x06004881 RID: 18561 RVA: 0x001AA9FC File Offset: 0x001A8BFC
	public List<ulong> EditingHistory
	{
		get
		{
			return this.editHistory;
		}
	}

	// Token: 0x17000573 RID: 1395
	// (get) Token: 0x06004882 RID: 18562 RVA: 0x001AAA04 File Offset: 0x001A8C04
	public global::BaseNetworkable UgcEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000574 RID: 1396
	// (get) Token: 0x06004883 RID: 18563 RVA: 0x001AAA08 File Offset: 0x001A8C08
	public string ContentString
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x040034CE RID: 13518
	public uint[] textureIDs = new uint[1];

	// Token: 0x040034CF RID: 13519
	private List<ulong> editHistory = new List<ulong>();
}
