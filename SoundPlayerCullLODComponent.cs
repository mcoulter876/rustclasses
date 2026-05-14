using System;

// Token: 0x020005A0 RID: 1440
public class SoundPlayerCullLODComponent : global::LODComponent
{
	// Token: 0x06003ED1 RID: 16081 RVA: 0x0017C724 File Offset: 0x0017A924
	private void OnValidate()
	{
		if (this.TargetSoundPlayer == null)
		{
			this.TargetSoundPlayer = base.GetComponent<global::SoundPlayer>();
		}
	}

	// Token: 0x04002AAE RID: 10926
	public float Distance = 100f;

	// Token: 0x04002AAF RID: 10927
	public global::SoundPlayer TargetSoundPlayer;
}
