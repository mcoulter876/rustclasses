using System;

// Token: 0x02000B74 RID: 2932
public class TriggerEnterTimer : global::TriggerBase
{
	// Token: 0x170006E9 RID: 1769
	// (get) Token: 0x06005823 RID: 22563 RVA: 0x001F30C4 File Offset: 0x001F12C4
	// (set) Token: 0x06005824 RID: 22564 RVA: 0x001F30CC File Offset: 0x001F12CC
	public TimeSince EnterTime { get; private set; }

	// Token: 0x06005825 RID: 22565 RVA: 0x001F30D8 File Offset: 0x001F12D8
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		bool hasAnyEntityContents = base.HasAnyEntityContents;
		base.OnEntityEnter(ent);
		if (!hasAnyEntityContents && base.HasAnyEntityContents)
		{
			this.EnterTime = 0f;
		}
	}
}
