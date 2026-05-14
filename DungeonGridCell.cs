using System;
using UnityEngine;

// Token: 0x02000D83 RID: 3459
public class DungeonGridCell : MonoBehaviour
{
	// Token: 0x06006082 RID: 24706 RVA: 0x00223EE0 File Offset: 0x002220E0
	public bool ShouldAvoid(uint id)
	{
		global::GameObjectRef[] avoidNeighbours = this.AvoidNeighbours;
		for (int i = 0; i < avoidNeighbours.Length; i++)
		{
			if (avoidNeighbours[i].resourceID == id)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06006083 RID: 24707 RVA: 0x00223F10 File Offset: 0x00222110
	protected void Awake()
	{
		if (global::TerrainMeta.Path)
		{
			global::TerrainMeta.Path.DungeonGridCells.Add(this);
		}
	}

	// Token: 0x04004F97 RID: 20375
	public global::DungeonGridConnectionType North;

	// Token: 0x04004F98 RID: 20376
	public global::DungeonGridConnectionType South;

	// Token: 0x04004F99 RID: 20377
	public global::DungeonGridConnectionType West;

	// Token: 0x04004F9A RID: 20378
	public global::DungeonGridConnectionType East;

	// Token: 0x04004F9B RID: 20379
	public global::DungeonGridConnectionVariant NorthVariant;

	// Token: 0x04004F9C RID: 20380
	public global::DungeonGridConnectionVariant SouthVariant;

	// Token: 0x04004F9D RID: 20381
	public global::DungeonGridConnectionVariant WestVariant;

	// Token: 0x04004F9E RID: 20382
	public global::DungeonGridConnectionVariant EastVariant;

	// Token: 0x04004F9F RID: 20383
	public global::GameObjectRef[] AvoidNeighbours;

	// Token: 0x04004FA0 RID: 20384
	public global::RendererLOD[] MapRendererLods;

	// Token: 0x04004FA1 RID: 20385
	public bool Replaceable;
}
