using System;
using UnityEngine;

// Token: 0x020008EF RID: 2287
public class PlayerModelCinematicList : global::PrefabAttribute, IClientComponent
{
	// Token: 0x06004CA4 RID: 19620 RVA: 0x001BDFA4 File Offset: 0x001BC1A4
	protected override Type GetIndexedType()
	{
		return typeof(global::PlayerModelCinematicList);
	}

	// Token: 0x06004CA5 RID: 19621 RVA: 0x001BDFB0 File Offset: 0x001BC1B0
	public override void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(preProcess, rootObj, name, serverside, clientside, bundling);
	}

	// Token: 0x040039EF RID: 14831
	public global::PlayerModelCinematicList.PlayerModelCinematicAnimation[] Animations;

	// Token: 0x020008F0 RID: 2288
	[Serializable]
	public struct PlayerModelCinematicAnimation
	{
		// Token: 0x040039F0 RID: 14832
		public string StateName;

		// Token: 0x040039F1 RID: 14833
		public string ClipName;

		// Token: 0x040039F2 RID: 14834
		public float Length;
	}
}
