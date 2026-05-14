using System;
using UnityEngine;

// Token: 0x02000A34 RID: 2612
public class NoPlayersIOReset : FacepunchBehaviour
{
	// Token: 0x060052E3 RID: 21219 RVA: 0x001DA544 File Offset: 0x001D8744
	protected void OnEnable()
	{
		base.InvokeRandomized(new Action(this.Check), this.timeBetweenChecks, this.timeBetweenChecks, this.timeBetweenChecks * 0.1f);
	}

	// Token: 0x060052E4 RID: 21220 RVA: 0x001DA570 File Offset: 0x001D8770
	protected void OnDisable()
	{
		base.CancelInvoke(new Action(this.Check));
	}

	// Token: 0x060052E5 RID: 21221 RVA: 0x001DA584 File Offset: 0x001D8784
	private void Check()
	{
		if (!global::PuzzleReset.AnyPlayersWithinDistance(base.transform, this.radius, 0f, false))
		{
			this.Reset();
		}
	}

	// Token: 0x060052E6 RID: 21222 RVA: 0x001DA5A8 File Offset: 0x001D87A8
	private void Reset()
	{
		foreach (global::IOEntity ioentity in this.entitiesToReset)
		{
			if (ioentity.IsValid() && ioentity.isServer)
			{
				ioentity.ResetIOState();
				ioentity.MarkDirty();
			}
		}
	}

	// Token: 0x040040D9 RID: 16601
	[SerializeField]
	private global::IOEntity[] entitiesToReset;

	// Token: 0x040040DA RID: 16602
	[SerializeField]
	private float radius;

	// Token: 0x040040DB RID: 16603
	[SerializeField]
	private float timeBetweenChecks;
}
