using System;
using System.Collections.Generic;
using Facepunch;

// Token: 0x0200084A RID: 2122
public static class EntityLinkEx
{
	// Token: 0x0600493D RID: 18749 RVA: 0x001ACCB0 File Offset: 0x001AAEB0
	public static void FreeLinks(this List<global::EntityLink> links)
	{
		for (int i = 0; i < links.Count; i++)
		{
			global::EntityLink entityLink = links[i];
			entityLink.Clear();
			Pool.Free<global::EntityLink>(ref entityLink);
		}
		links.Clear();
	}

	// Token: 0x0600493E RID: 18750 RVA: 0x001ACCEC File Offset: 0x001AAEEC
	public static void ClearLinks(this List<global::EntityLink> links)
	{
		for (int i = 0; i < links.Count; i++)
		{
			links[i].Clear();
		}
	}

	// Token: 0x0600493F RID: 18751 RVA: 0x001ACD18 File Offset: 0x001AAF18
	public static void AddLinks(this List<global::EntityLink> links, global::BaseEntity entity, global::Socket_Base[] sockets)
	{
		foreach (global::Socket_Base socket in sockets)
		{
			global::EntityLink entityLink = Pool.Get<global::EntityLink>();
			entityLink.Setup(entity, socket);
			links.Add(entityLink);
		}
	}
}
