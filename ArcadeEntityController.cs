using System;
using UnityEngine;

// Token: 0x020003B7 RID: 951
public class ArcadeEntityController : global::BaseMonoBehaviour
{
	// Token: 0x170003C9 RID: 969
	// (get) Token: 0x060035DD RID: 13789 RVA: 0x001558A0 File Offset: 0x00153AA0
	// (set) Token: 0x060035DE RID: 13790 RVA: 0x001558B0 File Offset: 0x00153AB0
	public Vector3 heading
	{
		get
		{
			return this.arcadeEntity.heading;
		}
		set
		{
			this.arcadeEntity.heading = value;
		}
	}

	// Token: 0x170003CA RID: 970
	// (get) Token: 0x060035DF RID: 13791 RVA: 0x001558C0 File Offset: 0x00153AC0
	// (set) Token: 0x060035E0 RID: 13792 RVA: 0x001558D4 File Offset: 0x00153AD4
	public Vector3 positionLocal
	{
		get
		{
			return this.arcadeEntity.transform.localPosition;
		}
		set
		{
			this.arcadeEntity.transform.localPosition = value;
		}
	}

	// Token: 0x170003CB RID: 971
	// (get) Token: 0x060035E1 RID: 13793 RVA: 0x001558E8 File Offset: 0x00153AE8
	// (set) Token: 0x060035E2 RID: 13794 RVA: 0x001558FC File Offset: 0x00153AFC
	public Vector3 positionWorld
	{
		get
		{
			return this.arcadeEntity.transform.position;
		}
		set
		{
			this.arcadeEntity.transform.position = value;
		}
	}

	// Token: 0x0400211A RID: 8474
	public global::BaseArcadeGame parentGame;

	// Token: 0x0400211B RID: 8475
	public global::ArcadeEntity arcadeEntity;

	// Token: 0x0400211C RID: 8476
	public global::ArcadeEntity sourceEntity;
}
