using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000641 RID: 1601
public class MeshRendererLookup
{
	// Token: 0x06004099 RID: 16537 RVA: 0x0018745C File Offset: 0x0018565C
	public void Apply()
	{
		global::MeshRendererLookup.LookupGroup lookupGroup = this.src;
		this.src = this.dst;
		this.dst = lookupGroup;
		this.dst.Clear();
	}

	// Token: 0x0600409A RID: 16538 RVA: 0x00187490 File Offset: 0x00185690
	public void Clear()
	{
		this.dst.Clear();
	}

	// Token: 0x0600409B RID: 16539 RVA: 0x001874A0 File Offset: 0x001856A0
	public void Add(global::MeshRendererInstance instance)
	{
		this.dst.Add(instance);
	}

	// Token: 0x0600409C RID: 16540 RVA: 0x001874B0 File Offset: 0x001856B0
	public global::MeshRendererLookup.LookupEntry Get(int index)
	{
		return this.src.Get(index);
	}

	// Token: 0x04002D74 RID: 11636
	public global::MeshRendererLookup.LookupGroup src = new global::MeshRendererLookup.LookupGroup();

	// Token: 0x04002D75 RID: 11637
	public global::MeshRendererLookup.LookupGroup dst = new global::MeshRendererLookup.LookupGroup();

	// Token: 0x02000642 RID: 1602
	public class LookupGroup
	{
		// Token: 0x0600409E RID: 16542 RVA: 0x001874E0 File Offset: 0x001856E0
		public void Clear()
		{
			this.data.Clear();
		}

		// Token: 0x0600409F RID: 16543 RVA: 0x001874F0 File Offset: 0x001856F0
		public void Add(global::MeshRendererInstance instance)
		{
			this.data.Add(new global::MeshRendererLookup.LookupEntry(instance));
		}

		// Token: 0x060040A0 RID: 16544 RVA: 0x00187504 File Offset: 0x00185704
		public global::MeshRendererLookup.LookupEntry Get(int index)
		{
			return this.data[index];
		}

		// Token: 0x04002D76 RID: 11638
		public List<global::MeshRendererLookup.LookupEntry> data = new List<global::MeshRendererLookup.LookupEntry>();
	}

	// Token: 0x02000643 RID: 1603
	public struct LookupEntry
	{
		// Token: 0x060040A2 RID: 16546 RVA: 0x00187528 File Offset: 0x00185728
		public LookupEntry(global::MeshRendererInstance instance)
		{
			this.renderer = instance.renderer;
		}

		// Token: 0x04002D77 RID: 11639
		public Renderer renderer;
	}
}
