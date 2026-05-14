using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

// Token: 0x02000E8D RID: 3725
public class PlaceRiverObjects : global::ProceduralComponent
{
	// Token: 0x06006479 RID: 25721 RVA: 0x002431E8 File Offset: 0x002413E8
	public override void Process(uint seed)
	{
		List<global::PathList> rivers = global::TerrainMeta.Path.Rivers;
		if (global::World.Networked)
		{
			using (List<global::PathList>.Enumerator enumerator = rivers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::PathList pathList = enumerator.Current;
					global::World.Spawn(pathList.Name, "assets/bundled/prefabs/autospawn/");
				}
				return;
			}
		}
		foreach (global::PathList pathList2 in rivers)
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
			foreach (global::PathList.PathObject obj4 in this.Path)
			{
				pathList2.SpawnAlong(ref seed, obj4);
			}
			foreach (global::PathList.SideObject obj5 in this.Side)
			{
				pathList2.SpawnSide(ref seed, obj5);
			}
			foreach (global::PathList.BasicObject obj6 in this.End)
			{
				pathList2.SpawnEnd(ref seed, obj6);
			}
			pathList2.ResetTrims();
		}
	}

	// Token: 0x04005396 RID: 21398
	public global::PathList.BasicObject[] Start;

	// Token: 0x04005397 RID: 21399
	public global::PathList.BasicObject[] End;

	// Token: 0x04005398 RID: 21400
	[FormerlySerializedAs("RiversideObjects")]
	public global::PathList.SideObject[] Side;

	// Token: 0x04005399 RID: 21401
	[FormerlySerializedAs("RiverObjects")]
	public global::PathList.PathObject[] Path;
}
