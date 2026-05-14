using System;
using System.Threading.Tasks;

// Token: 0x02000E0E RID: 3598
public class GenerateDecorTopology : global::ProceduralComponent
{
	// Token: 0x06006348 RID: 25416 RVA: 0x00232784 File Offset: 0x00230984
	public override void Process(uint seed)
	{
		global::TerrainTopologyMap topomap = global::TerrainMeta.TopologyMap;
		int topores = topomap.res;
		Parallel.For(0, topores, delegate(int z)
		{
			for (int i = 0; i < topores; i++)
			{
				if (topomap.GetTopology(i, z, 4194306))
				{
					topomap.AddTopology(i, z, 512);
				}
				else if (!this.KeepExisting)
				{
					topomap.RemoveTopology(i, z, 512);
				}
			}
		});
	}

	// Token: 0x040051A1 RID: 20897
	public bool KeepExisting = true;
}
