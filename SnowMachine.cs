using System;

// Token: 0x02000421 RID: 1057
public class SnowMachine : global::FogMachine
{
	// Token: 0x0600375E RID: 14174 RVA: 0x0015CE3C File Offset: 0x0015B03C
	public override bool MotionModeEnabled()
	{
		return false;
	}

	// Token: 0x0600375F RID: 14175 RVA: 0x0015CE40 File Offset: 0x0015B040
	public override void EnableFogField()
	{
		base.EnableFogField();
		this.tempTrigger.gameObject.SetActive(true);
	}

	// Token: 0x06003760 RID: 14176 RVA: 0x0015CE5C File Offset: 0x0015B05C
	public override void FinishFogging()
	{
		base.FinishFogging();
		this.tempTrigger.gameObject.SetActive(false);
	}

	// Token: 0x0400234E RID: 9038
	public global::AdaptMeshToTerrain snowMesh;

	// Token: 0x0400234F RID: 9039
	public global::TriggerTemperature tempTrigger;
}
