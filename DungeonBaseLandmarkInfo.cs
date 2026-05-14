using System;
using UnityEngine;

// Token: 0x02000D7C RID: 3452
[RequireComponent(typeof(global::DungeonBaseLink))]
public class DungeonBaseLandmarkInfo : global::LandmarkInfo
{
	// Token: 0x06006076 RID: 24694 RVA: 0x00223C30 File Offset: 0x00221E30
	protected override void Awake()
	{
		base.Awake();
		this.baseLink = base.GetComponent<global::DungeonBaseLink>();
	}

	// Token: 0x17000786 RID: 1926
	// (get) Token: 0x06006077 RID: 24695 RVA: 0x00223C44 File Offset: 0x00221E44
	public override global::MapLayer MapLayer
	{
		get
		{
			if (this.layer != null)
			{
				return this.layer.Value;
			}
			global::DungeonBaseInfo dungeonBaseInfo = global::TerrainMeta.Path.FindClosest<global::DungeonBaseInfo>(global::TerrainMeta.Path.DungeonBaseEntrances, this.baseLink.transform.position);
			if (dungeonBaseInfo == null)
			{
				Debug.LogWarning("Couldn't determine which underwater lab a DungeonBaseLandmarkInfo belongs to", this);
				this.shouldDisplayOnMap = false;
				this.layer = new global::MapLayer?(global::MapLayer.Overworld);
				return this.layer.Value;
			}
			int num = -1;
			for (int i = 0; i < dungeonBaseInfo.Floors.Count; i++)
			{
				if (dungeonBaseInfo.Floors[i].Links.Contains(this.baseLink))
				{
					num = i;
				}
			}
			if (num >= 0)
			{
				this.layer = new global::MapLayer?(global::MapLayer.Underwater1 + num);
			}
			else
			{
				Debug.LogWarning("Couldn't determine the floor of a DungeonBaseLandmarkInfo", this);
				this.shouldDisplayOnMap = false;
				this.layer = new global::MapLayer?(global::MapLayer.Overworld);
			}
			return this.layer.Value;
		}
	}

	// Token: 0x04004F7C RID: 20348
	private global::DungeonBaseLink baseLink;

	// Token: 0x04004F7D RID: 20349
	private global::MapLayer? layer;
}
