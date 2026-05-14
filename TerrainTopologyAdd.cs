using System;
using UnityEngine;

// Token: 0x02000EA8 RID: 3752
public class TerrainTopologyAdd : global::TerrainModifier
{
	// Token: 0x060064C6 RID: 25798 RVA: 0x002456DC File Offset: 0x002438DC
	protected override void Apply(Vector3 position, float opacity, float radius, float fade)
	{
		if (!global::TerrainMeta.TopologyMap)
		{
			return;
		}
		global::TerrainMeta.TopologyMap.AddTopology(position, (int)this.TopologyType, radius, fade);
	}

	// Token: 0x040053E7 RID: 21479
	[InspectorFlags]
	public TerrainTopology.Enum TopologyType = TerrainTopology.Enum.Decor;
}
