using System;
using UnityEngine;

// Token: 0x0200084B RID: 2123
public struct EntityRef
{
	// Token: 0x06004940 RID: 18752 RVA: 0x001ACD4C File Offset: 0x001AAF4C
	public bool IsSet()
	{
		return this.id_cached.IsValid;
	}

	// Token: 0x06004941 RID: 18753 RVA: 0x001ACD5C File Offset: 0x001AAF5C
	public bool IsValid(bool serverside)
	{
		return this.Get(serverside).IsValid();
	}

	// Token: 0x06004942 RID: 18754 RVA: 0x001ACD6C File Offset: 0x001AAF6C
	public void Set(global::BaseEntity ent)
	{
		this.ent_cached = ent;
		this.id_cached = default(NetworkableId);
		if (this.ent_cached.IsValid())
		{
			this.id_cached = this.ent_cached.net.ID;
		}
	}

	// Token: 0x06004943 RID: 18755 RVA: 0x001ACDA4 File Offset: 0x001AAFA4
	public global::BaseEntity Get(bool serverside)
	{
		if (this.ent_cached == null && this.id_cached.IsValid)
		{
			if (serverside)
			{
				this.ent_cached = (global::BaseNetworkable.serverEntities.Find(this.id_cached) as global::BaseEntity);
			}
			else
			{
				Debug.LogWarning("EntityRef: Looking for clientside entities on pure server!");
			}
		}
		if (!this.ent_cached.IsValid())
		{
			this.ent_cached = null;
		}
		return this.ent_cached;
	}

	// Token: 0x17000583 RID: 1411
	// (get) Token: 0x06004944 RID: 18756 RVA: 0x001ACE10 File Offset: 0x001AB010
	// (set) Token: 0x06004945 RID: 18757 RVA: 0x001ACE3C File Offset: 0x001AB03C
	public NetworkableId uid
	{
		get
		{
			if (this.ent_cached.IsValid())
			{
				this.id_cached = this.ent_cached.net.ID;
			}
			return this.id_cached;
		}
		set
		{
			this.id_cached = value;
			if (!this.id_cached.IsValid)
			{
				this.ent_cached = null;
				return;
			}
			if (this.ent_cached.IsValid() && this.ent_cached.net.ID == this.id_cached)
			{
				return;
			}
			this.ent_cached = null;
		}
	}

	// Token: 0x04003566 RID: 13670
	internal global::BaseEntity ent_cached;

	// Token: 0x04003567 RID: 13671
	internal NetworkableId id_cached;
}
