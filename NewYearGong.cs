using System;
using Network;
using Rust;
using UnityEngine;

// Token: 0x02000254 RID: 596
public class NewYearGong : global::BaseCombatEntity
{
	// Token: 0x06002732 RID: 10034 RVA: 0x000F7880 File Offset: 0x000F5A80
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("NewYearGong.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002733 RID: 10035 RVA: 0x000F78C0 File Offset: 0x000F5AC0
	public override void Hurt(global::HitInfo info)
	{
		if (!info.damageTypes.IsMeleeType() && !info.damageTypes.Has(Rust.DamageType.Bullet) && !info.damageTypes.Has(Rust.DamageType.Arrow))
		{
			base.Hurt(info);
			return;
		}
		Vector3 a = this.gongCentre.InverseTransformPoint(info.HitPositionWorld);
		a.z = 0f;
		float num = Vector3.Distance(a, Vector3.zero);
		if (num < this.gongRadius)
		{
			if (Time.time - this.lastSound > this.minTimeBetweenSounds)
			{
				this.lastSound = Time.time;
				base.ClientRPC(global::RpcTarget.NetworkGroup("PlaySound"), Mathf.Clamp01(num / this.gongRadius));
				return;
			}
		}
		else
		{
			base.Hurt(info);
		}
	}

	// Token: 0x0400154A RID: 5450
	public global::SoundDefinition gongSound;

	// Token: 0x0400154B RID: 5451
	public float minTimeBetweenSounds = 0.25f;

	// Token: 0x0400154C RID: 5452
	public GameObject soundRoot;

	// Token: 0x0400154D RID: 5453
	public Transform gongCentre;

	// Token: 0x0400154E RID: 5454
	public float gongRadius = 1f;

	// Token: 0x0400154F RID: 5455
	public AnimationCurve pitchCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x04001550 RID: 5456
	public Animator gongAnimator;

	// Token: 0x04001551 RID: 5457
	private float lastSound;
}
