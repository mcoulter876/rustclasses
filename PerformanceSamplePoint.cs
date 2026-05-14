using System;

// Token: 0x0200126B RID: 4715
public struct PerformanceSamplePoint
{
	// Token: 0x06006E9A RID: 28314 RVA: 0x00274EFC File Offset: 0x002730FC
	public global::PerformanceSamplePoint Add(global::PerformanceSamplePoint other)
	{
		return new global::PerformanceSamplePoint
		{
			UpdateCount = this.UpdateCount + other.UpdateCount,
			FixedUpdateCount = this.FixedUpdateCount + other.FixedUpdateCount,
			RenderCount = this.RenderCount + other.RenderCount,
			PreCull = this.PreCull + other.PreCull,
			Update = this.Update + other.Update,
			LateUpdate = this.LateUpdate + other.LateUpdate,
			PhysicsUpdate = this.PhysicsUpdate + other.PhysicsUpdate,
			Render = this.Render + other.Render,
			FixedUpdate = this.FixedUpdate + other.FixedUpdate,
			TotalCPU = this.TotalCPU + other.TotalCPU,
			CpuUpdateCount = this.CpuUpdateCount + other.CpuUpdateCount
		};
	}

	// Token: 0x04006804 RID: 26628
	public int UpdateCount;

	// Token: 0x04006805 RID: 26629
	public int FixedUpdateCount;

	// Token: 0x04006806 RID: 26630
	public int RenderCount;

	// Token: 0x04006807 RID: 26631
	public TimeSpan PreCull;

	// Token: 0x04006808 RID: 26632
	public TimeSpan Update;

	// Token: 0x04006809 RID: 26633
	public TimeSpan LateUpdate;

	// Token: 0x0400680A RID: 26634
	public TimeSpan PhysicsUpdate;

	// Token: 0x0400680B RID: 26635
	public TimeSpan Render;

	// Token: 0x0400680C RID: 26636
	public TimeSpan FixedUpdate;

	// Token: 0x0400680D RID: 26637
	public TimeSpan TotalCPU;

	// Token: 0x0400680E RID: 26638
	public int CpuUpdateCount;
}
