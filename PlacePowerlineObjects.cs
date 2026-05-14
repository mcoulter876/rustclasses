using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

// Token: 0x02000E8C RID: 3724
public class PlacePowerlineObjects : global::ProceduralComponent
{
	// Token: 0x06006477 RID: 25719 RVA: 0x00243024 File Offset: 0x00241224
	public override void Process(uint seed)
	{
		List<global::PathList> powerlines = global::TerrainMeta.Path.Powerlines;
		if (global::World.Networked)
		{
			using (List<global::PathList>.Enumerator enumerator = powerlines.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::PathList pathList = enumerator.Current;
					global::World.Spawn(pathList.Name, "assets/bundled/prefabs/autospawn/");
				}
				return;
			}
		}
		foreach (global::PathList pathList2 in powerlines)
		{
			foreach (global::PathList.BasicObject obj in this.Start)
			{
				pathList2.TrimStart(obj);
			}
			foreach (global::PathList.BasicObject obj2 in this.End)
			{
				pathList2.TrimEnd(obj2);
			}
			foreach (global::PathList.BasicObject obj3 in this.Start)
			{
				pathList2.SpawnStart(ref seed, obj3);
			}
			foreach (global::PathList.BasicObject obj4 in this.End)
			{
				pathList2.SpawnEnd(ref seed, obj4);
			}
			foreach (global::PathList.PathObject obj5 in this.Path)
			{
				pathList2.SpawnAlong(ref seed, obj5);
			}
			foreach (global::PathList.SideObject obj6 in this.Side)
			{
				pathList2.SpawnSide(ref seed, obj6);
			}
			pathList2.ResetTrims();
		}
	}

	// Token: 0x04005392 RID: 21394
	public global::PathList.BasicObject[] Start;

	// Token: 0x04005393 RID: 21395
	public global::PathList.BasicObject[] End;

	// Token: 0x04005394 RID: 21396
	public global::PathList.SideObject[] Side;

	// Token: 0x04005395 RID: 21397
	[FormerlySerializedAs("PowerlineObjects")]
	public global::PathList.PathObject[] Path;
}
