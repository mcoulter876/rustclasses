using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000457 RID: 1111
public class RuntimePath : global::IAIPath
{
	// Token: 0x17000400 RID: 1024
	// (get) Token: 0x06003899 RID: 14489 RVA: 0x001624BC File Offset: 0x001606BC
	// (set) Token: 0x0600389A RID: 14490 RVA: 0x001624C4 File Offset: 0x001606C4
	public global::IAIPathNode[] Nodes { get; set; } = new global::IAIPathNode[0];

	// Token: 0x17000401 RID: 1025
	// (get) Token: 0x0600389B RID: 14491 RVA: 0x001624D0 File Offset: 0x001606D0
	public ReadOnlySpan<global::IAIPathSpeedZone> SpeedZones
	{
		get
		{
			return this.speedZones.ListAsReadOnlySpan<global::IAIPathSpeedZone>();
		}
	}

	// Token: 0x17000402 RID: 1026
	// (get) Token: 0x0600389C RID: 14492 RVA: 0x001624E0 File Offset: 0x001606E0
	public ReadOnlySpan<global::IAIPathInterestNode> InterestNodes
	{
		get
		{
			return this.interestNodes.ListAsReadOnlySpan<global::IAIPathInterestNode>();
		}
	}

	// Token: 0x0600389D RID: 14493 RVA: 0x001624F0 File Offset: 0x001606F0
	public global::IAIPathNode GetClosestToPoint(Vector3 point)
	{
		global::IAIPathNode result = this.Nodes[0];
		float num = float.PositiveInfinity;
		foreach (global::IAIPathNode iaipathNode in this.Nodes)
		{
			float sqrMagnitude = (point - iaipathNode.Position).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = iaipathNode;
			}
		}
		return result;
	}

	// Token: 0x0600389E RID: 14494 RVA: 0x0016254C File Offset: 0x0016074C
	public void GetNodesNear(Vector3 point, ref List<global::IAIPathNode> nearNodes, float dist = 10f)
	{
		foreach (global::IAIPathNode iaipathNode in this.Nodes)
		{
			if ((Vector3Ex.XZ(point) - Vector3Ex.XZ(iaipathNode.Position)).sqrMagnitude <= dist * dist)
			{
				nearNodes.Add(iaipathNode);
			}
		}
	}

	// Token: 0x0600389F RID: 14495 RVA: 0x001625A0 File Offset: 0x001607A0
	public global::IAIPathInterestNode GetRandomInterestNodeAwayFrom(Vector3 from, float dist = 10f)
	{
		global::IAIPathInterestNode iaipathInterestNode = null;
		int num = 0;
		while (iaipathInterestNode == null && num < 20)
		{
			iaipathInterestNode = this.interestNodes[UnityEngine.Random.Range(0, this.interestNodes.Count)];
			if ((iaipathInterestNode.Position - from).sqrMagnitude >= dist * dist)
			{
				break;
			}
			iaipathInterestNode = null;
			num++;
		}
		if (iaipathInterestNode == null)
		{
			Debug.LogError("Returning default interest zone");
			iaipathInterestNode = this.interestNodes[0];
		}
		return iaipathInterestNode;
	}

	// Token: 0x060038A0 RID: 14496 RVA: 0x00162614 File Offset: 0x00160814
	public void AddInterestNode(global::IAIPathInterestNode interestNode)
	{
		if (this.interestNodes.Contains(interestNode))
		{
			return;
		}
		this.interestNodes.Add(interestNode);
	}

	// Token: 0x060038A1 RID: 14497 RVA: 0x00162634 File Offset: 0x00160834
	public void AddSpeedZone(global::IAIPathSpeedZone speedZone)
	{
		if (this.speedZones.Contains(speedZone))
		{
			return;
		}
		this.speedZones.Add(speedZone);
	}

	// Token: 0x0400245F RID: 9311
	private List<global::IAIPathSpeedZone> speedZones = new List<global::IAIPathSpeedZone>();

	// Token: 0x04002460 RID: 9312
	private List<global::IAIPathInterestNode> interestNodes = new List<global::IAIPathInterestNode>();
}
