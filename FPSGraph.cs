using System;
using ConVar;
using UnityEngine;

// Token: 0x020010B3 RID: 4275
public class FPSGraph : global::Graph
{
	// Token: 0x06006B28 RID: 27432 RVA: 0x0026B540 File Offset: 0x00269740
	public void Refresh()
	{
		base.enabled = (ConVar.FPS.graph > 0);
		this.Area.width = (float)(this.Resolution = Mathf.Clamp(ConVar.FPS.graph, 0, Screen.width));
	}

	// Token: 0x06006B29 RID: 27433 RVA: 0x0026B580 File Offset: 0x00269780
	protected void OnEnable()
	{
		this.Refresh();
	}

	// Token: 0x06006B2A RID: 27434 RVA: 0x0026B588 File Offset: 0x00269788
	protected override float GetValue()
	{
		return 1f / UnityEngine.Time.deltaTime;
	}

	// Token: 0x06006B2B RID: 27435 RVA: 0x0026B598 File Offset: 0x00269798
	protected override Color GetColor(float value)
	{
		if (value < 10f)
		{
			return Color.red;
		}
		if (value >= 30f)
		{
			return Color.green;
		}
		return Color.yellow;
	}
}
