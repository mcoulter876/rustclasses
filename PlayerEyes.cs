using System;
using UnityEngine;

// Token: 0x020008EA RID: 2282
public class PlayerEyes : global::EntityComponent<global::BasePlayer>
{
	// Token: 0x170005BA RID: 1466
	// (get) Token: 0x06004C76 RID: 19574 RVA: 0x001BD5F4 File Offset: 0x001BB7F4
	public Vector3 worldMountedPosition
	{
		get
		{
			if (base.baseEntity && base.baseEntity.isMounted)
			{
				Vector3 vector = base.baseEntity.GetMounted().EyePositionForPlayer(base.baseEntity, this.GetLookRotation());
				if (vector != Vector3.zero)
				{
					return vector;
				}
			}
			return this.worldStandingPosition;
		}
	}

	// Token: 0x170005BB RID: 1467
	// (get) Token: 0x06004C77 RID: 19575 RVA: 0x001BD650 File Offset: 0x001BB850
	public Vector3 worldStandingPosition
	{
		get
		{
			return base.transform.position + global::PlayerEyes.EyeOffset;
		}
	}

	// Token: 0x170005BC RID: 1468
	// (get) Token: 0x06004C78 RID: 19576 RVA: 0x001BD668 File Offset: 0x001BB868
	public Vector3 worldCrouchedPosition
	{
		get
		{
			return this.worldStandingPosition + global::PlayerEyes.DuckOffset;
		}
	}

	// Token: 0x170005BD RID: 1469
	// (get) Token: 0x06004C79 RID: 19577 RVA: 0x001BD67C File Offset: 0x001BB87C
	public Vector3 worldCrawlingPosition
	{
		get
		{
			return this.worldStandingPosition + global::PlayerEyes.CrawlOffset;
		}
	}

	// Token: 0x170005BE RID: 1470
	// (get) Token: 0x06004C7A RID: 19578 RVA: 0x001BD690 File Offset: 0x001BB890
	public Vector3 position
	{
		get
		{
			if (!base.baseEntity || !base.baseEntity.isMounted)
			{
				return base.transform.position + base.transform.rotation * (global::PlayerEyes.EyeOffset + this.viewOffset) + this.BodyLeanOffset;
			}
			Vector3 vector = base.baseEntity.GetMounted().EyePositionForPlayer(base.baseEntity, this.GetLookRotation());
			if (vector != Vector3.zero)
			{
				return vector;
			}
			return base.transform.position + base.transform.up * (global::PlayerEyes.EyeOffset.y + this.viewOffset.Get().y) + this.BodyLeanOffset;
		}
	}

	// Token: 0x170005BF RID: 1471
	// (get) Token: 0x06004C7B RID: 19579 RVA: 0x001BD770 File Offset: 0x001BB970
	private Vector3 BodyLeanOffset
	{
		get
		{
			return Vector3.zero;
		}
	}

	// Token: 0x170005C0 RID: 1472
	// (get) Token: 0x06004C7C RID: 19580 RVA: 0x001BD778 File Offset: 0x001BB978
	public Vector3 center
	{
		get
		{
			if (base.baseEntity && base.baseEntity.isMounted)
			{
				Vector3 vector = base.baseEntity.GetMounted().EyeCenterForPlayer(base.baseEntity, this.GetLookRotation());
				if (vector != Vector3.zero)
				{
					return vector;
				}
			}
			return base.transform.position + base.transform.up * (global::PlayerEyes.EyeOffset.y + global::PlayerEyes.DuckOffset.y);
		}
	}

	// Token: 0x170005C1 RID: 1473
	// (get) Token: 0x06004C7D RID: 19581 RVA: 0x001BD800 File Offset: 0x001BBA00
	public Vector3 offset
	{
		get
		{
			return base.transform.up * (global::PlayerEyes.EyeOffset.y + this.viewOffset.Get().y);
		}
	}

	// Token: 0x170005C2 RID: 1474
	// (get) Token: 0x06004C7E RID: 19582 RVA: 0x001BD830 File Offset: 0x001BBA30
	// (set) Token: 0x06004C7F RID: 19583 RVA: 0x001BD844 File Offset: 0x001BBA44
	public Quaternion rotation
	{
		get
		{
			return this.parentRotation * this.bodyRotation;
		}
		set
		{
			this.bodyRotation = Quaternion.Inverse(this.parentRotation) * value;
		}
	}

	// Token: 0x170005C3 RID: 1475
	// (get) Token: 0x06004C80 RID: 19584 RVA: 0x001BD860 File Offset: 0x001BBA60
	// (set) Token: 0x06004C81 RID: 19585 RVA: 0x001BD868 File Offset: 0x001BBA68
	public Quaternion bodyRotation { get; set; }

	// Token: 0x170005C4 RID: 1476
	// (get) Token: 0x06004C82 RID: 19586 RVA: 0x001BD874 File Offset: 0x001BBA74
	public Quaternion parentRotation
	{
		get
		{
			if (base.baseEntity.isMounted || !(base.transform.parent != null))
			{
				return Quaternion.identity;
			}
			return Quaternion.Euler(0f, base.transform.parent.rotation.eulerAngles.y, 0f);
		}
	}

	// Token: 0x06004C83 RID: 19587 RVA: 0x001BD8D4 File Offset: 0x001BBAD4
	public void NetworkUpdate(Quaternion rot)
	{
		if (base.baseEntity.IsCrawling())
		{
			this.viewOffset = global::PlayerEyes.CrawlOffset;
		}
		else
		{
			this.viewOffset = Vector3.zero;
			this.viewOffset = Vector3.Lerp(this.viewOffset, global::PlayerEyes.DuckOffset, base.baseEntity.modelState.ducking);
		}
		this.bodyRotation = rot;
	}

	// Token: 0x06004C84 RID: 19588 RVA: 0x001BD948 File Offset: 0x001BBB48
	public Vector3 MovementForward()
	{
		return Quaternion.Euler(new Vector3(0f, this.rotation.eulerAngles.y, 0f)) * Vector3.forward;
	}

	// Token: 0x06004C85 RID: 19589 RVA: 0x001BD988 File Offset: 0x001BBB88
	public Vector3 MovementRight()
	{
		return Quaternion.Euler(new Vector3(0f, this.rotation.eulerAngles.y, 0f)) * Vector3.right;
	}

	// Token: 0x06004C86 RID: 19590 RVA: 0x001BD9C8 File Offset: 0x001BBBC8
	public Ray BodyRay()
	{
		return new Ray(this.position, this.BodyForward());
	}

	// Token: 0x06004C87 RID: 19591 RVA: 0x001BD9DC File Offset: 0x001BBBDC
	public Vector3 BodyForward()
	{
		return this.rotation * Vector3.forward;
	}

	// Token: 0x06004C88 RID: 19592 RVA: 0x001BD9F0 File Offset: 0x001BBBF0
	public Vector3 BodyRight()
	{
		return this.rotation * Vector3.right;
	}

	// Token: 0x06004C89 RID: 19593 RVA: 0x001BDA04 File Offset: 0x001BBC04
	public Vector3 BodyUp()
	{
		return this.rotation * Vector3.up;
	}

	// Token: 0x06004C8A RID: 19594 RVA: 0x001BDA18 File Offset: 0x001BBC18
	public Ray HeadRay()
	{
		return new Ray(this.position, this.HeadForward());
	}

	// Token: 0x06004C8B RID: 19595 RVA: 0x001BDA2C File Offset: 0x001BBC2C
	public Vector3 HeadForward()
	{
		return this.GetLookRotation() * Vector3.forward;
	}

	// Token: 0x06004C8C RID: 19596 RVA: 0x001BDA40 File Offset: 0x001BBC40
	public Vector3 HeadRight()
	{
		return this.GetLookRotation() * Vector3.right;
	}

	// Token: 0x06004C8D RID: 19597 RVA: 0x001BDA54 File Offset: 0x001BBC54
	public Vector3 HeadUp()
	{
		return this.GetLookRotation() * Vector3.up;
	}

	// Token: 0x06004C8E RID: 19598 RVA: 0x001BDA68 File Offset: 0x001BBC68
	public Quaternion GetLookRotation()
	{
		return this.rotation;
	}

	// Token: 0x06004C8F RID: 19599 RVA: 0x001BDA70 File Offset: 0x001BBC70
	public Quaternion GetAimRotation()
	{
		return this.rotation;
	}

	// Token: 0x0400394E RID: 14670
	public static readonly Vector3 EyeOffset = new Vector3(0f, 1.5f, 0f);

	// Token: 0x0400394F RID: 14671
	public static readonly Vector3 DuckOffset = new Vector3(0f, -0.6f, 0f);

	// Token: 0x04003950 RID: 14672
	public static readonly Vector3 CrawlOffset = new Vector3(0f, -1.15f, 0.175f);

	// Token: 0x04003951 RID: 14673
	public static readonly Vector3 ParachuteOffset = new Vector3(0f, -1.45f, 0.3f);

	// Token: 0x04003952 RID: 14674
	public Vector3 thirdPersonSleepingOffset = new Vector3(0.43f, 1.25f, 0.7f);

	// Token: 0x04003953 RID: 14675
	public global::LazyAimProperties defaultLazyAim;

	// Token: 0x04003954 RID: 14676
	private global::EncryptedValue<Vector3> viewOffset = Vector3.zero;
}
