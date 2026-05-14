using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using Rust;

// Token: 0x02000408 RID: 1032
public class PhotoEntity : global::ImageStorageEntity, global::IUGCBrowserEntity
{
	// Token: 0x170003D8 RID: 984
	// (get) Token: 0x060036FD RID: 14077 RVA: 0x0015B004 File Offset: 0x00159204
	// (set) Token: 0x060036FE RID: 14078 RVA: 0x0015B00C File Offset: 0x0015920C
	public ulong PhotographerSteamId { get; private set; }

	// Token: 0x170003D9 RID: 985
	// (get) Token: 0x060036FF RID: 14079 RVA: 0x0015B018 File Offset: 0x00159218
	// (set) Token: 0x06003700 RID: 14080 RVA: 0x0015B020 File Offset: 0x00159220
	public uint ImageCrc { get; private set; }

	// Token: 0x170003DA RID: 986
	// (get) Token: 0x06003701 RID: 14081 RVA: 0x0015B02C File Offset: 0x0015922C
	protected override uint CrcToLoad
	{
		get
		{
			return this.ImageCrc;
		}
	}

	// Token: 0x06003702 RID: 14082 RVA: 0x0015B034 File Offset: 0x00159234
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.photo != null)
		{
			this.PhotographerSteamId = info.msg.photo.photographerSteamId;
			this.ImageCrc = info.msg.photo.imageCrc;
		}
	}

	// Token: 0x170003DB RID: 987
	// (get) Token: 0x06003703 RID: 14083 RVA: 0x0015B084 File Offset: 0x00159284
	public override bool ShouldTransferAssociatedFiles
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003704 RID: 14084 RVA: 0x0015B088 File Offset: 0x00159288
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.photo = Pool.Get<Photo>();
		info.msg.photo.photographerSteamId = this.PhotographerSteamId;
		info.msg.photo.imageCrc = this.ImageCrc;
	}

	// Token: 0x06003705 RID: 14085 RVA: 0x0015B0D8 File Offset: 0x001592D8
	public void SetImageData(ulong steamId, byte[] data)
	{
		this.ImageCrc = global::FileStorage.server.Store(data, global::FileStorage.Type.jpg, this.net.ID, 0U);
		this.PhotographerSteamId = steamId;
	}

	// Token: 0x06003706 RID: 14086 RVA: 0x0015B100 File Offset: 0x00159300
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		if (!Rust.Application.isQuitting && this.net != null)
		{
			global::FileStorage.server.RemoveAllByEntity(this.net.ID);
		}
	}

	// Token: 0x170003DC RID: 988
	// (get) Token: 0x06003707 RID: 14087 RVA: 0x0015B12C File Offset: 0x0015932C
	public uint[] GetContentCRCs
	{
		get
		{
			if (this.ImageCrc <= 0U)
			{
				return Array.Empty<uint>();
			}
			return new uint[]
			{
				this.ImageCrc
			};
		}
	}

	// Token: 0x06003708 RID: 14088 RVA: 0x0015B14C File Offset: 0x0015934C
	public void ClearContent()
	{
		this.ImageCrc = 0U;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x170003DD RID: 989
	// (get) Token: 0x06003709 RID: 14089 RVA: 0x0015B15C File Offset: 0x0015935C
	public global::UGCType ContentType
	{
		get
		{
			return global::UGCType.ImageJpg;
		}
	}

	// Token: 0x170003DE RID: 990
	// (get) Token: 0x0600370A RID: 14090 RVA: 0x0015B160 File Offset: 0x00159360
	public List<ulong> EditingHistory
	{
		get
		{
			if (this.PhotographerSteamId <= 0UL)
			{
				return new List<ulong>();
			}
			return new List<ulong>
			{
				this.PhotographerSteamId
			};
		}
	}

	// Token: 0x170003DF RID: 991
	// (get) Token: 0x0600370B RID: 14091 RVA: 0x0015B184 File Offset: 0x00159384
	public global::BaseNetworkable UgcEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x170003E0 RID: 992
	// (get) Token: 0x0600370C RID: 14092 RVA: 0x0015B188 File Offset: 0x00159388
	public string ContentString
	{
		get
		{
			return string.Empty;
		}
	}
}
