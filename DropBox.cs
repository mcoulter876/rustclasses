using System;
using UnityEngine;

// Token: 0x0200034F RID: 847
public class DropBox : global::Mailbox
{
	// Token: 0x0600341F RID: 13343 RVA: 0x0014EB6C File Offset: 0x0014CD6C
	public override bool PlayerIsOwner(global::BasePlayer player)
	{
		return this.PlayerBehind(player);
	}

	// Token: 0x06003420 RID: 13344 RVA: 0x0014EB78 File Offset: 0x0014CD78
	public bool PlayerBehind(global::BasePlayer player)
	{
		float num = Vector3.Dot(base.transform.forward, (player.transform.position - base.transform.position).normalized);
		bool flag = global::GamePhysics.LineOfSight(player.eyes.position, this.EyePoint.position, 2162688, null);
		return num <= 0f && flag;
	}

	// Token: 0x06003421 RID: 13345 RVA: 0x0014EBE8 File Offset: 0x0014CDE8
	public bool PlayerInfront(global::BasePlayer player)
	{
		return Vector3.Dot(base.transform.forward, (player.transform.position - base.transform.position).normalized) >= 0.7f;
	}

	// Token: 0x06003422 RID: 13346 RVA: 0x0014EC34 File Offset: 0x0014CE34
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x04001F1F RID: 7967
	public Transform EyePoint;
}
