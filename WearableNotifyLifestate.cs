using System;
using UnityEngine.Events;

// Token: 0x02000BC4 RID: 3012
public class WearableNotifyLifestate : global::WearableNotify
{
	// Token: 0x04004750 RID: 18256
	public global::BaseCombatEntity.LifeState TargetState;

	// Token: 0x04004751 RID: 18257
	public UnityEvent OnTargetState = new UnityEvent();

	// Token: 0x04004752 RID: 18258
	public UnityEvent OnTargetStateFailed = new UnityEvent();
}
