using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D98 RID: 3480
public class TerrainPathChildObjects : MonoBehaviour
{
	// Token: 0x060060AD RID: 24749 RVA: 0x00224874 File Offset: 0x00222A74
	protected void Awake()
	{
		if (!global::World.Cached && !global::World.Networked)
		{
			List<Vector3> list = new List<Vector3>();
			foreach (object obj in base.transform)
			{
				Transform transform = (Transform)obj;
				list.Add(transform.position);
			}
			if (list.Count >= 2)
			{
				global::InfrastructureType type = this.Type;
				if (type != global::InfrastructureType.Road)
				{
					if (type == global::InfrastructureType.Power)
					{
						global::PathList pathList = new global::PathList("Powerline " + global::TerrainMeta.Path.Powerlines.Count.ToString(), list.ToArray());
						pathList.Width = this.Width;
						pathList.InnerFade = this.Fade * 0.5f;
						pathList.OuterFade = this.Fade * 0.5f;
						pathList.MeshOffset = this.Offset * 0.3f;
						pathList.TerrainOffset = this.Offset;
						pathList.Topology = (int)this.Topology;
						pathList.Splat = (int)this.Splat;
						pathList.Spline = this.Spline;
						pathList.Path.RecalculateTangents();
						global::TerrainMeta.Path.Powerlines.Add(pathList);
					}
				}
				else
				{
					global::PathList pathList2 = new global::PathList("Road " + global::TerrainMeta.Path.Roads.Count.ToString(), list.ToArray());
					pathList2.Width = this.Width;
					pathList2.InnerFade = this.Fade * 0.5f;
					pathList2.OuterFade = this.Fade * 0.5f;
					pathList2.MeshOffset = this.Offset * 0.3f;
					pathList2.TerrainOffset = this.Offset;
					pathList2.Topology = (int)this.Topology;
					pathList2.Splat = (int)this.Splat;
					pathList2.Spline = this.Spline;
					pathList2.Path.RecalculateTangents();
					global::TerrainMeta.Path.Roads.Add(pathList2);
				}
			}
		}
		global::GameManager.Destroy(base.gameObject, 0f);
	}

	// Token: 0x060060AE RID: 24750 RVA: 0x00224AB4 File Offset: 0x00222CB4
	protected void OnDrawGizmos()
	{
		bool flag = false;
		Vector3 a = Vector3.zero;
		foreach (object obj in base.transform)
		{
			Vector3 position = ((Transform)obj).position;
			if (flag)
			{
				Gizmos.color = new Color(0.5f, 0.5f, 0.5f, 1f);
				global::GizmosUtil.DrawWirePath(a, position, 0.5f * this.Width);
			}
			a = position;
			flag = true;
		}
	}

	// Token: 0x04004FE2 RID: 20450
	public bool Spline = true;

	// Token: 0x04004FE3 RID: 20451
	public float Width;

	// Token: 0x04004FE4 RID: 20452
	public float Offset;

	// Token: 0x04004FE5 RID: 20453
	public float Fade;

	// Token: 0x04004FE6 RID: 20454
	[InspectorFlags]
	public TerrainSplat.Enum Splat = TerrainSplat.Enum.Dirt;

	// Token: 0x04004FE7 RID: 20455
	[InspectorFlags]
	public TerrainTopology.Enum Topology = TerrainTopology.Enum.Road;

	// Token: 0x04004FE8 RID: 20456
	public global::InfrastructureType Type;
}
