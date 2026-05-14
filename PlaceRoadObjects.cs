using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

// Token: 0x02000E8E RID: 3726
public class PlaceRoadObjects : global::ProceduralComponent
{
	// Token: 0x0600647B RID: 25723 RVA: 0x002433AC File Offset: 0x002415AC
	public override void Process(uint seed)
	{
		List<global::PathList> roads = global::TerrainMeta.Path.Roads;
		if (global::World.Networked)
		{
			using (List<global::PathList>.Enumerator enumerator = roads.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::PathList pathList = enumerator.Current;
					global::World.Spawn(pathList.Name, "assets/bundled/prefabs/autospawn/");
				}
				return;
			}
		}
		foreach (global::PathList pathList2 in roads)
		{
			if (pathList2.Hierarchy < 2)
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
	}

	// Token: 0x0400539A RID: 21402
	public global::PathList.BasicObject[] Start;

	// Token: 0x0400539B RID: 21403
	public global::PathList.BasicObject[] End;

	// Token: 0x0400539C RID: 21404
	[FormerlySerializedAs("RoadsideObjects")]
	public global::PathList.SideObject[] Side;

	// Token: 0x0400539D RID: 21405
	[FormerlySerializedAs("RoadObjects")]
	public global::PathList.PathObject[] Path;
}
