using System;
using UnityEngine;

// Token: 0x02000415 RID: 1045
public class IceFence : global::GraveyardFence
{
	// Token: 0x06003737 RID: 14135 RVA: 0x0015C108 File Offset: 0x0015A308
	public int GetStyleFromID()
	{
		uint num = (uint)this.net.ID.Value;
		return SeedRandom.Range(ref num, 0, this.styles.Length);
	}

	// Token: 0x06003738 RID: 14136 RVA: 0x0015C138 File Offset: 0x0015A338
	public override void ServerInit()
	{
		base.ServerInit();
		this.InitStyle();
		this.UpdatePillars();
	}

	// Token: 0x06003739 RID: 14137 RVA: 0x0015C14C File Offset: 0x0015A34C
	public void InitStyle()
	{
		if (this.init)
		{
			return;
		}
		this.SetStyle(this.GetStyleFromID());
	}

	// Token: 0x0600373A RID: 14138 RVA: 0x0015C164 File Offset: 0x0015A364
	public void SetStyle(int style)
	{
		GameObject[] array = this.styles;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(false);
		}
		this.styles[style].gameObject.SetActive(true);
	}

	// Token: 0x0600373B RID: 14139 RVA: 0x0015C1A8 File Offset: 0x0015A3A8
	public override void UpdatePillars()
	{
		base.UpdatePillars();
	}

	// Token: 0x0400230C RID: 8972
	public GameObject[] styles;

	// Token: 0x0400230D RID: 8973
	private bool init;

	// Token: 0x0400230E RID: 8974
	public global::AdaptMeshToTerrain snowMesh;
}
