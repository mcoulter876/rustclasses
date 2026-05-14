using System;
using UnityEngine;

// Token: 0x0200049D RID: 1181
public class SeekerTest : global::BaseEntity, global::SeekerTarget.ISeekerTargetOwner
{
	// Token: 0x060039A1 RID: 14753 RVA: 0x0016668C File Offset: 0x0016488C
	public override void ServerInit()
	{
		global::SeekerTarget.SetSeekerTarget(this, global::SeekerTarget.SeekerStrength.MEDIUM);
		base.ServerInit();
	}

	// Token: 0x060039A2 RID: 14754 RVA: 0x001666A0 File Offset: 0x001648A0
	public void Update()
	{
		if (Time.time > this.nextFlareRegenTime)
		{
			this.numFlares = Mathf.Clamp(this.numFlares + 1, 0, this.maxFlares);
			this.nextFlareRegenTime = Time.time + this.timeBetweenFlares;
		}
	}

	// Token: 0x060039A3 RID: 14755 RVA: 0x001666DC File Offset: 0x001648DC
	public void DoFlare()
	{
		if (this.numFlares == 0)
		{
			return;
		}
		this.numFlares--;
		if (this.useRoadFlares)
		{
			global::GameManager.server.CreateEntity(this.roadFlare.resourcePath, this.flareSpawnPoint.position, default(Quaternion), true).Spawn();
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.OnFire, true, false, true);
		global::SeekerTarget.SetSeekerTarget(this, global::SeekerTarget.SeekerStrength.OFF);
		base.Invoke(new Action(this.ClearFlares), this.flareDuration);
	}

	// Token: 0x060039A4 RID: 14756 RVA: 0x00166764 File Offset: 0x00164964
	public void ClearFlares()
	{
		base.SetFlag(global::BaseEntity.Flags.OnFire, false, false, true);
		global::SeekerTarget.SetSeekerTarget(this, global::SeekerTarget.SeekerStrength.MEDIUM);
	}

	// Token: 0x060039A5 RID: 14757 RVA: 0x0016677C File Offset: 0x0016497C
	public override void OnEntityMessage(global::BaseEntity from, string msg)
	{
		if (msg == "RadarLock")
		{
			if (!base.IsInvoking(new Action(this.DoFlare)))
			{
				base.Invoke(new Action(this.DoFlare), UnityEngine.Random.Range(0.5f, 1f));
				return;
			}
		}
		else
		{
			if (msg == "RadarWarning")
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
				base.Invoke(new Action(this.ClearWarning), 1f);
				return;
			}
			base.OnEntityMessage(from, msg);
		}
	}

	// Token: 0x060039A6 RID: 14758 RVA: 0x00166808 File Offset: 0x00164A08
	public void ClearWarning()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
	}

	// Token: 0x060039A7 RID: 14759 RVA: 0x00166818 File Offset: 0x00164A18
	public override void DestroyShared()
	{
		if (base.isServer)
		{
			global::SeekerTarget.SetSeekerTarget(this, global::SeekerTarget.SeekerStrength.OFF);
		}
		base.DestroyShared();
	}

	// Token: 0x060039A8 RID: 14760 RVA: 0x00166830 File Offset: 0x00164A30
	public bool IsValidHomingTarget()
	{
		return true;
	}

	// Token: 0x040025CA RID: 9674
	public global::GameObjectRef roadFlare;

	// Token: 0x040025CB RID: 9675
	public bool useRoadFlares;

	// Token: 0x040025CC RID: 9676
	public int numFlares = 3;

	// Token: 0x040025CD RID: 9677
	public int maxFlares = 3;

	// Token: 0x040025CE RID: 9678
	public float flareRegenTime = 10f;

	// Token: 0x040025CF RID: 9679
	public float timeBetweenFlares = 10f;

	// Token: 0x040025D0 RID: 9680
	public Transform flareSpawnPoint;

	// Token: 0x040025D1 RID: 9681
	public float flareDuration = 5f;

	// Token: 0x040025D2 RID: 9682
	private float nextFlareRegenTime;
}
