using System;

// Token: 0x020008FB RID: 2299
public class PlayerCache : StableObjectCache<global::BasePlayer>
{
	// Token: 0x170005D2 RID: 1490
	// (get) Token: 0x06004CC6 RID: 19654 RVA: 0x001BE378 File Offset: 0x001BC578
	public StableObjectCache<global::BasePlayer>.ValidView ValidPlayers
	{
		get
		{
			return new StableObjectCache<global::BasePlayer>.ValidView(this);
		}
	}

	// Token: 0x170005D3 RID: 1491
	// (get) Token: 0x06004CC7 RID: 19655 RVA: 0x001BE380 File Offset: 0x001BC580
	public ReadOnlySpan<global::BasePlayer> Players
	{
		get
		{
			return base.Objects;
		}
	}

	// Token: 0x170005D4 RID: 1492
	// (get) Token: 0x06004CC8 RID: 19656 RVA: 0x001BE390 File Offset: 0x001BC590
	public ReadOnlySpan<global::BaseEntity> AsEntities
	{
		get
		{
			global::BaseEntity[] objects = base.Objects;
			return objects;
		}
	}

	// Token: 0x06004CC9 RID: 19657 RVA: 0x001BE3AC File Offset: 0x001BC5AC
	public PlayerCache(int initialCapacity) : base(initialCapacity)
	{
	}
}
