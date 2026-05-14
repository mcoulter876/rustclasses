using System;
using UnityEngine;

// Token: 0x02000C99 RID: 3225
public class MissionEntity : global::BaseMonoBehaviour, global::IOnParentDestroying
{
	// Token: 0x06005CD3 RID: 23763 RVA: 0x0020DAA8 File Offset: 0x0020BCA8
	public void OnParentDestroying()
	{
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x06005CD4 RID: 23764 RVA: 0x0020DAB0 File Offset: 0x0020BCB0
	public virtual void Setup(global::BasePlayer assignee, global::BaseMission.MissionInstance instance, string identifier, bool wantsSuccessCleanup, bool wantsFailedCleanup)
	{
		this.identifier = identifier;
		this.cleanupOnMissionFailed = wantsFailedCleanup;
		this.cleanupOnMissionSuccess = wantsSuccessCleanup;
		global::BaseEntity entity = this.GetEntity();
		if (entity)
		{
			entity.SendMessage("MissionSetupPlayer", assignee, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06005CD5 RID: 23765 RVA: 0x0020DAF0 File Offset: 0x0020BCF0
	public virtual void MissionStarted(global::BasePlayer assignee, global::BaseMission.MissionInstance instance)
	{
		global::IMissionEntityListener[] componentsInChildren = base.GetComponentsInChildren<global::IMissionEntityListener>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].MissionStarted(assignee, instance);
		}
	}

	// Token: 0x06005CD6 RID: 23766 RVA: 0x0020DB1C File Offset: 0x0020BD1C
	public virtual void MissionEnded(global::BasePlayer assignee, global::BaseMission.MissionInstance instance)
	{
		global::IMissionEntityListener[] componentsInChildren = base.GetComponentsInChildren<global::IMissionEntityListener>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].MissionEnded(assignee, instance);
		}
		instance.spawnedMissionEntities.Remove(this.identifier);
		if ((this.cleanupOnMissionSuccess && (instance.status == global::BaseMission.MissionStatus.Completed || instance.status == global::BaseMission.MissionStatus.Accomplished)) || (this.cleanupOnMissionFailed && instance.status == global::BaseMission.MissionStatus.Failed))
		{
			global::BaseEntity entity = this.GetEntity();
			if (entity)
			{
				entity.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
	}

	// Token: 0x06005CD7 RID: 23767 RVA: 0x0020DBA4 File Offset: 0x0020BDA4
	public global::BaseEntity GetEntity()
	{
		return base.GetComponent<global::BaseEntity>();
	}

	// Token: 0x04004B83 RID: 19331
	public string identifier;

	// Token: 0x04004B84 RID: 19332
	public bool cleanupOnMissionSuccess = true;

	// Token: 0x04004B85 RID: 19333
	public bool cleanupOnMissionFailed = true;
}
