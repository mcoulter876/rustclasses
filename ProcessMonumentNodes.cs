using System;
using System.Collections.Generic;

// Token: 0x02000E8F RID: 3727
public class ProcessMonumentNodes : global::ProceduralComponent
{
	// Token: 0x0600647D RID: 25725 RVA: 0x0024357C File Offset: 0x0024177C
	public override void Process(uint seed)
	{
		List<global::MonumentNode> monumentNodes = SingletonComponent<global::WorldSetup>.Instance.MonumentNodes;
		if (!global::World.Cached)
		{
			for (int i = 0; i < monumentNodes.Count; i++)
			{
				monumentNodes[i].Process(ref seed);
			}
		}
		monumentNodes.Clear();
	}
}
