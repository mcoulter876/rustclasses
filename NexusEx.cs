using System;
using System.Collections.Generic;
using Facepunch;
using Facepunch.Nexus.Models;

// Token: 0x020011A7 RID: 4519
public class NexusEx : Nexus
{
	// Token: 0x17000867 RID: 2151
	// (get) Token: 0x06006CE8 RID: 27880 RVA: 0x002704A8 File Offset: 0x0026E6A8
	public string Key { get; }

	// Token: 0x17000868 RID: 2152
	// (get) Token: 0x06006CE9 RID: 27881 RVA: 0x002704B0 File Offset: 0x0026E6B0
	public HashSet<StringView> TagsSet { get; }

	// Token: 0x06006CEA RID: 27882 RVA: 0x002704B8 File Offset: 0x0026E6B8
	public NexusEx(string endpoint, Nexus nexus)
	{
		base.NexusId = nexus.NexusId;
		base.Name = nexus.Name;
		base.LastReset = nexus.LastReset;
		base.ZoneCount = nexus.ZoneCount;
		base.MaxPlayers = nexus.MaxPlayers;
		base.OnlinePlayers = nexus.OnlinePlayers;
		base.QueuedPlayers = nexus.QueuedPlayers;
		base.Build = nexus.Build;
		base.Protocol = nexus.Protocol;
		base.Tags = nexus.Tags;
		this.Key = string.Format("{0}#{1}", endpoint, nexus.NexusId);
		if (!string.IsNullOrEmpty(base.Tags))
		{
			List<StringView> collection = Pool.Get<List<StringView>>();
			base.Tags.Split(',', collection);
			this.TagsSet = new HashSet<StringView>(collection, StringView.ComparerIgnoreCase.Instance);
			return;
		}
		this.TagsSet = global::NexusEx.Empty;
	}

	// Token: 0x040064F3 RID: 25843
	public static HashSet<StringView> Empty = new HashSet<StringView>();
}
