using System;

// Token: 0x02000CF1 RID: 3313
[AttributeUsage(AttributeTargets.Property)]
public class SyncAttribute : Attribute
{
	// Token: 0x1700074B RID: 1867
	// (get) Token: 0x06005E7F RID: 24191 RVA: 0x002175D8 File Offset: 0x002157D8
	// (set) Token: 0x06005E80 RID: 24192 RVA: 0x002175E0 File Offset: 0x002157E0
	public bool Pack { get; set; } = true;

	// Token: 0x1700074C RID: 1868
	// (get) Token: 0x06005E81 RID: 24193 RVA: 0x002175EC File Offset: 0x002157EC
	// (set) Token: 0x06005E82 RID: 24194 RVA: 0x002175F4 File Offset: 0x002157F4
	public bool Autosave { get; set; }

	// Token: 0x1700074D RID: 1869
	// (get) Token: 0x06005E83 RID: 24195 RVA: 0x00217600 File Offset: 0x00215800
	// (set) Token: 0x06005E84 RID: 24196 RVA: 0x00217608 File Offset: 0x00215808
	public bool RequireChange { get; set; } = true;

	// Token: 0x1700074E RID: 1870
	// (get) Token: 0x06005E85 RID: 24197 RVA: 0x00217614 File Offset: 0x00215814
	// (set) Token: 0x06005E86 RID: 24198 RVA: 0x0021761C File Offset: 0x0021581C
	public bool InvalidateCache { get; set; } = true;
}
