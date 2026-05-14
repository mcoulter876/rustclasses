using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000638 RID: 1592
public class MeshColliderLookup
{
	// Token: 0x0600407C RID: 16508 RVA: 0x001863AC File Offset: 0x001845AC
	public void Apply()
	{
		global::MeshColliderLookup.LookupGroup lookupGroup = this.src;
		this.src = this.dst;
		this.dst = lookupGroup;
		this.dst.Clear();
	}

	// Token: 0x0600407D RID: 16509 RVA: 0x001863E0 File Offset: 0x001845E0
	public void Add(global::MeshColliderInstance instance)
	{
		this.dst.Add(instance);
	}

	// Token: 0x0600407E RID: 16510 RVA: 0x001863F0 File Offset: 0x001845F0
	public global::MeshColliderLookup.LookupEntry Get(int index)
	{
		return this.src.Get(index);
	}

	// Token: 0x04002D52 RID: 11602
	public global::MeshColliderLookup.LookupGroup src = new global::MeshColliderLookup.LookupGroup();

	// Token: 0x04002D53 RID: 11603
	public global::MeshColliderLookup.LookupGroup dst = new global::MeshColliderLookup.LookupGroup();

	// Token: 0x02000639 RID: 1593
	public class LookupGroup
	{
		// Token: 0x06004080 RID: 16512 RVA: 0x00186420 File Offset: 0x00184620
		public void Clear()
		{
			this.data.Clear();
			this.indices.Clear();
		}

		// Token: 0x06004081 RID: 16513 RVA: 0x00186438 File Offset: 0x00184638
		public void Add(global::MeshColliderInstance instance)
		{
			this.data.Add(new global::MeshColliderLookup.LookupEntry(instance));
			int item = this.data.Count - 1;
			int num = instance.data.triangles.Length / 3;
			for (int i = 0; i < num; i++)
			{
				this.indices.Add(item);
			}
		}

		// Token: 0x06004082 RID: 16514 RVA: 0x0018648C File Offset: 0x0018468C
		public global::MeshColliderLookup.LookupEntry Get(int index)
		{
			return this.data[this.indices[index]];
		}

		// Token: 0x04002D54 RID: 11604
		public List<global::MeshColliderLookup.LookupEntry> data = new List<global::MeshColliderLookup.LookupEntry>();

		// Token: 0x04002D55 RID: 11605
		public List<int> indices = new List<int>();
	}

	// Token: 0x0200063A RID: 1594
	public struct LookupEntry
	{
		// Token: 0x06004084 RID: 16516 RVA: 0x001864C8 File Offset: 0x001846C8
		public LookupEntry(global::MeshColliderInstance instance)
		{
			this.transform = instance.transform;
			this.rigidbody = instance.rigidbody;
			this.collider = instance.collider;
			this.bounds = instance.bounds;
		}

		// Token: 0x04002D56 RID: 11606
		public Transform transform;

		// Token: 0x04002D57 RID: 11607
		public Rigidbody rigidbody;

		// Token: 0x04002D58 RID: 11608
		public Collider collider;

		// Token: 0x04002D59 RID: 11609
		public OBB bounds;
	}
}
