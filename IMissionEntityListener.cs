using System;

// Token: 0x02000C97 RID: 3223
public interface IMissionEntityListener
{
	// Token: 0x06005CCA RID: 23754
	void MissionStarted(global::BasePlayer assignee, global::BaseMission.MissionInstance instance);

	// Token: 0x06005CCB RID: 23755
	void MissionEnded(global::BasePlayer assignee, global::BaseMission.MissionInstance instance);
}
