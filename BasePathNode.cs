using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200044D RID: 1101
public class BasePathNode : MonoBehaviour, global::IAIPathNode
{
	// Token: 0x170003F2 RID: 1010
	// (get) Token: 0x06003863 RID: 14435 RVA: 0x00161E2C File Offset: 0x0016002C
	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x170003F3 RID: 1011
	// (get) Token: 0x06003864 RID: 14436 RVA: 0x00161E3C File Offset: 0x0016003C
	public bool Straightaway
	{
		get
		{
			return this.straightaway;
		}
	}

	// Token: 0x170003F4 RID: 1012
	// (get) Token: 0x06003865 RID: 14437 RVA: 0x00161E44 File Offset: 0x00160044
	public IEnumerable<global::IAIPathNode> Linked
	{
		get
		{
			return this.linked;
		}
	}

	// Token: 0x06003866 RID: 14438 RVA: 0x00161E4C File Offset: 0x0016004C
	public bool IsValid()
	{
		return base.transform != null;
	}

	// Token: 0x06003867 RID: 14439 RVA: 0x00161E5C File Offset: 0x0016005C
	public void AddLink(global::IAIPathNode link)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003868 RID: 14440 RVA: 0x00161E64 File Offset: 0x00160064
	public void OnDrawGizmosSelected()
	{
	}

	// Token: 0x0400243D RID: 9277
	public global::BasePath Path;

	// Token: 0x0400243E RID: 9278
	public List<global::BasePathNode> linked;

	// Token: 0x0400243F RID: 9279
	public float maxVelocityOnApproach = -1f;

	// Token: 0x04002440 RID: 9280
	public bool straightaway;
}
