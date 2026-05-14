using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000458 RID: 1112
public class RuntimePathNode : global::IAIPathNode
{
	// Token: 0x17000403 RID: 1027
	// (get) Token: 0x060038A3 RID: 14499 RVA: 0x00162680 File Offset: 0x00160880
	// (set) Token: 0x060038A4 RID: 14500 RVA: 0x00162688 File Offset: 0x00160888
	public Vector3 Position { get; set; }

	// Token: 0x17000404 RID: 1028
	// (get) Token: 0x060038A5 RID: 14501 RVA: 0x00162694 File Offset: 0x00160894
	// (set) Token: 0x060038A6 RID: 14502 RVA: 0x0016269C File Offset: 0x0016089C
	public bool Straightaway { get; set; }

	// Token: 0x17000405 RID: 1029
	// (get) Token: 0x060038A7 RID: 14503 RVA: 0x001626A8 File Offset: 0x001608A8
	public IEnumerable<global::IAIPathNode> Linked
	{
		get
		{
			return this.linked;
		}
	}

	// Token: 0x060038A8 RID: 14504 RVA: 0x001626B0 File Offset: 0x001608B0
	public RuntimePathNode(Vector3 position)
	{
		this.Position = position;
	}

	// Token: 0x060038A9 RID: 14505 RVA: 0x001626CC File Offset: 0x001608CC
	public bool IsValid()
	{
		return true;
	}

	// Token: 0x060038AA RID: 14506 RVA: 0x001626D0 File Offset: 0x001608D0
	public void AddLink(global::IAIPathNode link)
	{
		this.linked.Add(link);
	}

	// Token: 0x04002463 RID: 9315
	private HashSet<global::IAIPathNode> linked = new HashSet<global::IAIPathNode>();
}
