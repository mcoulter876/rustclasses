using System;

// Token: 0x02000B93 RID: 2963
public interface IPathListener
{
	// Token: 0x060058B2 RID: 22706
	void OnSplinePathTrigger(int pathId, global::WorldSpline spline, int direction);

	// Token: 0x060058B3 RID: 22707
	void OnBasePathTrigger(int pathId, global::BasePath path);
}
