using System;
using System.Collections.Generic;

// Token: 0x02000E90 RID: 3728
public class ProcessProceduralObjects : global::ProceduralComponent
{
	// Token: 0x0600647F RID: 25727 RVA: 0x002435C8 File Offset: 0x002417C8
	public override void Process(uint seed)
	{
		List<global::ProceduralObject> proceduralObjects = SingletonComponent<global::WorldSetup>.Instance.ProceduralObjects;
		if (!global::World.Cached)
		{
			for (int i = 0; i < proceduralObjects.Count; i++)
			{
				global::ProceduralObject proceduralObject = proceduralObjects[i];
				if (proceduralObject)
				{
					proceduralObject.Process();
				}
			}
		}
		proceduralObjects.Clear();
	}

	// Token: 0x170007BF RID: 1983
	// (get) Token: 0x06006480 RID: 25728 RVA: 0x00243614 File Offset: 0x00241814
	public override bool RunOnCache
	{
		get
		{
			return true;
		}
	}
}
