using System;
using UnityEngine;

// Token: 0x0200078F RID: 1935
public interface IAIGroupable
{
	// Token: 0x0600453A RID: 17722
	bool AddMember(global::IAIGroupable member);

	// Token: 0x0600453B RID: 17723
	void RemoveMember(global::IAIGroupable member);

	// Token: 0x0600453C RID: 17724
	void JoinGroup(global::IAIGroupable leader, global::BaseEntity leaderEntity);

	// Token: 0x0600453D RID: 17725
	void SetGroupRoamRootPosition(Vector3 rootPos);

	// Token: 0x0600453E RID: 17726
	bool InGroup();

	// Token: 0x0600453F RID: 17727
	void LeaveGroup();

	// Token: 0x06004540 RID: 17728
	void SetUngrouped();
}
