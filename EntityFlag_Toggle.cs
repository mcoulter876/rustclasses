using System;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x020007FE RID: 2046
public class EntityFlag_Toggle : global::EntityComponent<global::BaseEntity>, global::IOnPostNetworkUpdate, global::IOnSendNetworkUpdate, IPrefabPreProcess
{
	// Token: 0x06004800 RID: 18432 RVA: 0x001A8AB0 File Offset: 0x001A6CB0
	protected void OnDisable()
	{
		this.hasRunOnce = false;
		this.lastToggleOn = false;
	}

	// Token: 0x06004801 RID: 18433 RVA: 0x001A8AC0 File Offset: 0x001A6CC0
	public void DoUpdate(global::BaseEntity entity)
	{
		bool flag = (this.flagCheck == global::EntityFlag_Toggle.FlagCheck.All) ? entity.HasFlag(this.flag) : entity.HasAny(this.flag);
		if (entity.HasAny(this.notFlag))
		{
			flag = false;
		}
		if (this.hasRunOnce && flag == this.lastToggleOn)
		{
			return;
		}
		this.hasRunOnce = true;
		this.lastToggleOn = flag;
		if (flag)
		{
			this.onFlagEnabled.Invoke();
		}
		else
		{
			this.onFlagDisabled.Invoke();
		}
		this.OnStateToggled(flag);
	}

	// Token: 0x06004802 RID: 18434 RVA: 0x001A8B44 File Offset: 0x001A6D44
	protected virtual void OnStateToggled(bool state)
	{
	}

	// Token: 0x06004803 RID: 18435 RVA: 0x001A8B48 File Offset: 0x001A6D48
	public void OnPostNetworkUpdate(global::BaseEntity entity)
	{
		if (base.baseEntity != entity)
		{
			return;
		}
		if (!this.runClientside)
		{
			return;
		}
		this.DoUpdate(entity);
	}

	// Token: 0x06004804 RID: 18436 RVA: 0x001A8B6C File Offset: 0x001A6D6C
	public void OnSendNetworkUpdate(global::BaseEntity entity)
	{
		if (!this.runServerside)
		{
			return;
		}
		this.DoUpdate(entity);
	}

	// Token: 0x1700055D RID: 1373
	// (get) Token: 0x06004805 RID: 18437 RVA: 0x001A8B80 File Offset: 0x001A6D80
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06004806 RID: 18438 RVA: 0x001A8B84 File Offset: 0x001A6D84
	public void PreProcess(IPrefabProcessor process, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		if ((!clientside || !this.runClientside) && (!serverside || !this.runServerside))
		{
			process.RemoveComponent(this);
		}
	}

	// Token: 0x04003471 RID: 13425
	public bool runClientside = true;

	// Token: 0x04003472 RID: 13426
	[Tooltip("Server-side only works if the EntityFlag_Toggle is on the same GameObject as the Entity")]
	public bool runServerside = true;

	// Token: 0x04003473 RID: 13427
	public global::BaseEntity.Flags flag;

	// Token: 0x04003474 RID: 13428
	[Tooltip("If multiple flags are defined in 'flag', should they all be set, or any?")]
	[SerializeField]
	private global::EntityFlag_Toggle.FlagCheck flagCheck;

	// Token: 0x04003475 RID: 13429
	[SerializeField]
	[Tooltip("Specify any flags that must NOT be on for this toggle to be on")]
	private global::BaseEntity.Flags notFlag;

	// Token: 0x04003476 RID: 13430
	[SerializeField]
	private UnityEvent onFlagEnabled = new UnityEvent();

	// Token: 0x04003477 RID: 13431
	[SerializeField]
	private UnityEvent onFlagDisabled = new UnityEvent();

	// Token: 0x04003478 RID: 13432
	internal bool hasRunOnce;

	// Token: 0x04003479 RID: 13433
	internal bool lastToggleOn;

	// Token: 0x020007FF RID: 2047
	private enum FlagCheck
	{
		// Token: 0x0400347B RID: 13435
		All,
		// Token: 0x0400347C RID: 13436
		Any
	}
}
