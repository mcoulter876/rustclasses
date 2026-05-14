using System;
using System.Collections.Generic;
using ProtoBuf;
using UnityEngine;

// Token: 0x02001134 RID: 4404
public class NoticeArea : SingletonComponent<global::NoticeArea>
{
	// Token: 0x06006C00 RID: 27648 RVA: 0x0026DA1C File Offset: 0x0026BC1C
	protected override void Awake()
	{
		base.Awake();
		this.notices.Clear();
		base.GetComponentsInChildren<global::IVitalNotice>(true, this.notices);
	}

	// Token: 0x04006223 RID: 25123
	public Canvas canvas;

	// Token: 0x04006224 RID: 25124
	public global::GameObjectRef itemPickupPrefab;

	// Token: 0x04006225 RID: 25125
	public global::GameObjectRef itemPickupCondensedText;

	// Token: 0x04006226 RID: 25126
	public global::GameObjectRef itemDroppedPrefab;

	// Token: 0x04006227 RID: 25127
	public AnimationCurve pickupSizeCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x04006228 RID: 25128
	public AnimationCurve pickupAlphaCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x04006229 RID: 25129
	public AnimationCurve reuseAlphaCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x0400622A RID: 25130
	public AnimationCurve reuseSizeCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x0400622B RID: 25131
	private List<global::IVitalNotice> notices = new List<global::IVitalNotice>();

	// Token: 0x0400622C RID: 25132
	public GameObject CustomVitalPrefab;

	// Token: 0x0400622D RID: 25133
	private CustomVitals customVitalsData;

	// Token: 0x0400622E RID: 25134
	private List<global::VitalNote> customVitalsObjects = new List<global::VitalNote>();
}
