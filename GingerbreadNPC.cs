using System;
using System.Runtime.CompilerServices;
using ConVar;
using ProtoBuf;
using UnityEngine;

// Token: 0x020004C0 RID: 1216
public class GingerbreadNPC : global::HumanNPC, IClientBrainStateListener
{
	// Token: 0x06003A6A RID: 14954 RVA: 0x001694B0 File Offset: 0x001676B0
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		info.HitMaterial = ConVar.Global.GingerbreadMaterialID();
	}

	// Token: 0x06003A6B RID: 14955 RVA: 0x001694C4 File Offset: 0x001676C4
	public override string Categorize()
	{
		return "Gingerbread";
	}

	// Token: 0x06003A6C RID: 14956 RVA: 0x001694CC File Offset: 0x001676CC
	public override bool ShouldDropActiveItem()
	{
		return false;
	}

	// Token: 0x17000420 RID: 1056
	// (get) Token: 0x06003A6D RID: 14957 RVA: 0x001694D0 File Offset: 0x001676D0
	protected override string CorpsePath
	{
		get
		{
			return this.CorpseResourcePath;
		}
	}

	// Token: 0x17000421 RID: 1057
	// (get) Token: 0x06003A6E RID: 14958 RVA: 0x001694D8 File Offset: 0x001676D8
	protected override string OverrideCorpseName
	{
		get
		{
			return "Gingerbread";
		}
	}

	// Token: 0x17000422 RID: 1058
	// (get) Token: 0x06003A6F RID: 14959 RVA: 0x001694E0 File Offset: 0x001676E0
	protected override bool ShouldCorpseTakeChildren
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000423 RID: 1059
	// (get) Token: 0x06003A70 RID: 14960 RVA: 0x001694E4 File Offset: 0x001676E4
	protected override bool KeepCorpseClothingIntact
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000424 RID: 1060
	// (get) Token: 0x06003A71 RID: 14961 RVA: 0x001694E8 File Offset: 0x001676E8
	protected override bool CopyInventoryToCorpse
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003A72 RID: 14962 RVA: 0x001694EC File Offset: 0x001676EC
	public override void AttackerInfo(PlayerLifeStory.DeathInfo info)
	{
		base.AttackerInfo(info);
		info.inflictorName = base.inventory.containerBelt.GetSlot(0).info.shortname;
		info.attackerName = base.ShortPrefabName;
	}

	// Token: 0x17000425 RID: 1061
	// (get) Token: 0x06003A73 RID: 14963 RVA: 0x00169524 File Offset: 0x00167724
	protected string CorpseResourcePath
	{
		get
		{
			bool flag = global::GingerbreadNPC.<get_CorpseResourcePath>g__GetFloatBasedOnUserID|19_0(this.userID, 4332UL) > 0.5f;
			if (this.OverrideCorpseMale.isValid && !flag)
			{
				return this.OverrideCorpseMale.resourcePath;
			}
			if (this.OverrideCorpseFemale.isValid && flag)
			{
				return this.OverrideCorpseFemale.resourcePath;
			}
			return "assets/prefabs/npc/murderer/murderer_corpse.prefab";
		}
	}

	// Token: 0x06003A74 RID: 14964 RVA: 0x00169590 File Offset: 0x00167790
	public void OnClientStateChanged(global::AIState state)
	{
	}

	// Token: 0x06003A76 RID: 14966 RVA: 0x0016959C File Offset: 0x0016779C
	[CompilerGenerated]
	internal static float <get_CorpseResourcePath>g__GetFloatBasedOnUserID|19_0(ulong steamid, ulong seed)
	{
		UnityEngine.Random.State state = UnityEngine.Random.state;
		UnityEngine.Random.InitState((int)(seed + steamid));
		float result = UnityEngine.Random.Range(0f, 1f);
		UnityEngine.Random.state = state;
		return result;
	}

	// Token: 0x0400263A RID: 9786
	public global::GameObjectRef OverrideCorpseMale;

	// Token: 0x0400263B RID: 9787
	public global::GameObjectRef OverrideCorpseFemale;

	// Token: 0x0400263C RID: 9788
	public PhysicMaterial HitMaterial;

	// Token: 0x0400263D RID: 9789
	public bool RoamAroundHomePoint;
}
