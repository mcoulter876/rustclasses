using System;
using UnityEngine;

// Token: 0x02000760 RID: 1888
public class AIMemory
{
	// Token: 0x0600448B RID: 17547 RVA: 0x0019A898 File Offset: 0x00198A98
	public void Clear()
	{
		this.Entity.Clear();
		this.Position.Clear();
		this.AIPoint.Clear();
	}

	// Token: 0x04003205 RID: 12805
	public global::AIMemoryBank<global::BaseEntity> Entity = new global::AIMemoryBank<global::BaseEntity>(global::MemoryBankType.Entity, 8);

	// Token: 0x04003206 RID: 12806
	public global::AIMemoryBank<Vector3> Position = new global::AIMemoryBank<Vector3>(global::MemoryBankType.Position, 8);

	// Token: 0x04003207 RID: 12807
	public global::AIMemoryBank<global::AIPoint> AIPoint = new global::AIMemoryBank<global::AIPoint>(global::MemoryBankType.AIPoint, 8);
}
