using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D7A RID: 3450
public class DungeonBaseInfo : global::LandmarkInfo
{
	// Token: 0x0600606C RID: 24684 RVA: 0x00223A2C File Offset: 0x00221C2C
	public float Distance(Vector3 position)
	{
		return (base.transform.position - position).magnitude;
	}

	// Token: 0x0600606D RID: 24685 RVA: 0x00223A54 File Offset: 0x00221C54
	public float SqrDistance(Vector3 position)
	{
		return (base.transform.position - position).sqrMagnitude;
	}

	// Token: 0x0600606E RID: 24686 RVA: 0x00223A7C File Offset: 0x00221C7C
	public void Add(global::DungeonBaseLink link)
	{
		this.Links.Add(link.gameObject);
		if (link.Type == global::DungeonBaseLinkType.End)
		{
			return;
		}
		global::DungeonBaseFloor dungeonBaseFloor = null;
		float num = float.MaxValue;
		for (int i = 0; i < this.Floors.Count; i++)
		{
			global::DungeonBaseFloor dungeonBaseFloor2 = this.Floors[i];
			float num2 = dungeonBaseFloor2.Distance(link.transform.position);
			if (num2 < 1f && num2 < num)
			{
				dungeonBaseFloor = dungeonBaseFloor2;
				num = num2;
			}
		}
		if (dungeonBaseFloor == null)
		{
			dungeonBaseFloor = new global::DungeonBaseFloor();
			dungeonBaseFloor.Links.Add(link);
			this.Floors.Add(dungeonBaseFloor);
			this.Floors.Sort((global::DungeonBaseFloor l, global::DungeonBaseFloor r) => l.SignedDistance(base.transform.position).CompareTo(r.SignedDistance(base.transform.position)));
			return;
		}
		dungeonBaseFloor.Links.Add(link);
	}

	// Token: 0x0600606F RID: 24687 RVA: 0x00223B3C File Offset: 0x00221D3C
	protected override void Awake()
	{
		base.Awake();
		if (global::TerrainMeta.Path)
		{
			global::TerrainMeta.Path.DungeonBaseEntrances.Add(this);
		}
	}

	// Token: 0x06006070 RID: 24688 RVA: 0x00223B60 File Offset: 0x00221D60
	protected void Start()
	{
		global::World.TrackSpawnedPrefab("DungeonBase", base.gameObject);
	}

	// Token: 0x04004F79 RID: 20345
	public List<GameObject> Links = new List<GameObject>();

	// Token: 0x04004F7A RID: 20346
	public List<global::DungeonBaseFloor> Floors = new List<global::DungeonBaseFloor>();
}
