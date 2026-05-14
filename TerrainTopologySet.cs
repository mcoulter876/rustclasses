using System;
using UnityEngine;

// Token: 0x02000EA9 RID: 3753
public class TerrainTopologySet : global::TerrainModifier
{
	// Token: 0x060064C8 RID: 25800 RVA: 0x00245714 File Offset: 0x00243914
	protected override void Apply(Vector3 position, float opacity, float radius, float fade)
	{
		if (!global::TerrainMeta.TopologyMap)
		{
			return;
		}
		global::TerrainMeta.TopologyMap.SetTopology(position, (int)this.TopologyType, radius, fade);
	}

	// Token: 0x040053E8 RID: 21480
	[InspectorFlags]
	public TerrainTopology.Enum TopologyType = TerrainTopology.Enum.Decor;
}
