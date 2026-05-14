using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200044C RID: 1100
public class BasePath : MonoBehaviour, global::IAIPath
{
	// Token: 0x170003F0 RID: 1008
	// (get) Token: 0x06003855 RID: 14421 RVA: 0x00161750 File Offset: 0x0015F950
	public ReadOnlySpan<global::IAIPathInterestNode> InterestNodes
	{
		get
		{
			return this.interestZones.ListAsReadOnlySpanOf<global::PathInterestNode, global::IAIPathInterestNode>();
		}
	}

	// Token: 0x170003F1 RID: 1009
	// (get) Token: 0x06003856 RID: 14422 RVA: 0x00161760 File Offset: 0x0015F960
	public ReadOnlySpan<global::IAIPathSpeedZone> SpeedZones
	{
		get
		{
			return this.speedZones.ListAsReadOnlySpanOf<global::PathSpeedZone, global::IAIPathSpeedZone>();
		}
	}

	// Token: 0x06003857 RID: 14423 RVA: 0x00161770 File Offset: 0x0015F970
	private void AddChildren()
	{
		if (this.nodes != null)
		{
			this.nodes.Clear();
			this.nodes.AddRange(base.GetComponentsInChildren<global::BasePathNode>());
			foreach (global::BasePathNode basePathNode in this.nodes)
			{
				basePathNode.Path = this;
			}
		}
		if (this.interestZones != null)
		{
			this.interestZones.Clear();
			this.interestZones.AddRange(base.GetComponentsInChildren<global::PathInterestNode>());
		}
		if (this.speedZones != null)
		{
			this.speedZones.Clear();
			this.speedZones.AddRange(base.GetComponentsInChildren<global::PathSpeedZone>());
		}
	}

	// Token: 0x06003858 RID: 14424 RVA: 0x00161830 File Offset: 0x0015FA30
	private void ClearChildren()
	{
		if (this.nodes != null)
		{
			foreach (global::BasePathNode basePathNode in this.nodes)
			{
				basePathNode.linked.Clear();
			}
		}
		this.nodes.Clear();
	}

	// Token: 0x06003859 RID: 14425 RVA: 0x00161898 File Offset: 0x0015FA98
	public static void AutoGenerateLinks(global::BasePath path, float maxRange = -1f)
	{
		path.AddChildren();
		foreach (global::BasePathNode basePathNode in path.nodes)
		{
			if (basePathNode.linked == null)
			{
				basePathNode.linked = new List<global::BasePathNode>();
			}
			else
			{
				basePathNode.linked.Clear();
			}
			foreach (global::BasePathNode basePathNode2 in path.nodes)
			{
				if (!(basePathNode == basePathNode2) && (maxRange == -1f || Vector3.Distance(basePathNode.Position, basePathNode2.Position) <= maxRange) && global::GamePhysics.LineOfSight(basePathNode.Position, basePathNode2.Position, 1503731969, null) && global::GamePhysics.LineOfSight(basePathNode2.Position, basePathNode.Position, 1503731969, null))
				{
					basePathNode.linked.Add(basePathNode2);
				}
			}
		}
	}

	// Token: 0x0600385A RID: 14426 RVA: 0x001619B0 File Offset: 0x0015FBB0
	public void GetNodesNear(Vector3 point, ref List<global::IAIPathNode> nearNodes, float dist = 10f)
	{
		foreach (global::BasePathNode basePathNode in this.nodes)
		{
			if ((Vector3Ex.XZ(point) - Vector3Ex.XZ(basePathNode.Position)).sqrMagnitude <= dist * dist)
			{
				nearNodes.Add(basePathNode);
			}
		}
	}

	// Token: 0x0600385B RID: 14427 RVA: 0x00161A28 File Offset: 0x0015FC28
	public global::IAIPathNode GetClosestToPoint(Vector3 point)
	{
		global::IAIPathNode result = this.nodes[0];
		float num = float.PositiveInfinity;
		foreach (global::BasePathNode basePathNode in this.nodes)
		{
			if (!(basePathNode == null) && !(basePathNode.transform == null))
			{
				float sqrMagnitude = (point - basePathNode.Position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = basePathNode;
				}
			}
		}
		return result;
	}

	// Token: 0x0600385C RID: 14428 RVA: 0x00161AC0 File Offset: 0x0015FCC0
	public global::IAIPathInterestNode GetRandomInterestNodeAwayFrom(Vector3 from, float dist = 10f)
	{
		global::IAIPathInterestNode iaipathInterestNode = null;
		int num = 0;
		while (iaipathInterestNode == null && num < 20)
		{
			iaipathInterestNode = this.interestZones[UnityEngine.Random.Range(0, this.interestZones.Count)];
			if ((iaipathInterestNode.Position - from).sqrMagnitude >= dist * dist)
			{
				break;
			}
			iaipathInterestNode = null;
			num++;
		}
		if (iaipathInterestNode == null)
		{
			Debug.LogError("REturning default interest zone");
			iaipathInterestNode = this.interestZones[0];
		}
		return iaipathInterestNode;
	}

	// Token: 0x0600385D RID: 14429 RVA: 0x00161B34 File Offset: 0x0015FD34
	public void AddInterestNode(global::IAIPathInterestNode interestZone)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600385E RID: 14430 RVA: 0x00161B3C File Offset: 0x0015FD3C
	public void AddSpeedZone(global::IAIPathSpeedZone speedZone)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600385F RID: 14431 RVA: 0x00161B44 File Offset: 0x0015FD44
	public float GetPathLength()
	{
		if (this.cachedLength != null)
		{
			return this.cachedLength.Value;
		}
		if (this.nodes.Count < 2)
		{
			return 0f;
		}
		this.cachedLength = new float?(0f);
		for (int i = 0; i < this.nodes.Count - 1; i++)
		{
			float num = Vector3.Distance(this.nodes[i].Position, this.nodes[i + 1].Position);
			this.cachedLength += num;
		}
		return this.cachedLength.Value;
	}

	// Token: 0x06003860 RID: 14432 RVA: 0x00161C10 File Offset: 0x0015FE10
	public float GetPathProgress(Vector3 position)
	{
		float num = 0f;
		for (int i = 0; i < this.nodes.Count - 1; i++)
		{
			Vector3 position2 = this.nodes[i].Position;
			Vector3 position3 = this.nodes[i + 1].Position;
			Vector3 normalized = (position2 - position3).normalized;
			Vector3 normalized2 = (position2 - position).normalized;
			Vector3 normalized3 = (position3 - position).normalized;
			float num2 = Vector3.Distance(position2, position3);
			float num3 = Vector3.Dot(normalized, normalized2);
			float num4 = Vector3.Dot(-normalized, normalized3);
			if (i == 0 && num3 < 0f)
			{
				return 0f;
			}
			if (num3 > -0.1f && num4 > -0.1f)
			{
				float num5 = Vector3.Distance(position2, position);
				return num + num5;
			}
			num += num2;
		}
		return this.GetPathLength();
	}

	// Token: 0x06003861 RID: 14433 RVA: 0x00161D00 File Offset: 0x0015FF00
	public void GetPointInPath(float normalisedTime, out Vector3 pos, out Vector3 rotation)
	{
		normalisedTime = Mathf.Clamp01(normalisedTime);
		pos = Vector3.zero;
		rotation = Vector3.zero;
		if (normalisedTime >= 1f)
		{
			List<global::BasePathNode> list = this.nodes;
			pos = list[list.Count - 1].Position;
			return;
		}
		float num = this.GetPathLength() * normalisedTime;
		float num2 = 0f;
		for (int i = 0; i < this.nodes.Count - 1; i++)
		{
			float num3 = Vector3.Distance(this.nodes[i].Position, this.nodes[i + 1].Position);
			if (num2 + num3 > num)
			{
				float t = (num - num2) / num3;
				pos = Vector3.Lerp(this.nodes[i].Position, this.nodes[i + 1].Position, t);
				rotation = (this.nodes[i + 1].Position - this.nodes[i].Position).normalized;
				return;
			}
			num2 += num3;
		}
	}

	// Token: 0x04002439 RID: 9273
	public List<global::BasePathNode> nodes;

	// Token: 0x0400243A RID: 9274
	public List<global::PathInterestNode> interestZones;

	// Token: 0x0400243B RID: 9275
	public List<global::PathSpeedZone> speedZones;

	// Token: 0x0400243C RID: 9276
	private float? cachedLength;
}
