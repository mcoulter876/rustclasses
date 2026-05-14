using System;

// Token: 0x02000426 RID: 1062
public class ItemModXMasTreeDecoration : global::ItemMod
{
	// Token: 0x04002359 RID: 9049
	public global::ItemModXMasTreeDecoration.xmasFlags flagsToChange;

	// Token: 0x02000427 RID: 1063
	public enum xmasFlags
	{
		// Token: 0x0400235B RID: 9051
		pineCones = 128,
		// Token: 0x0400235C RID: 9052
		candyCanes = 256,
		// Token: 0x0400235D RID: 9053
		gingerbreadMen = 512,
		// Token: 0x0400235E RID: 9054
		Tinsel = 1024,
		// Token: 0x0400235F RID: 9055
		Balls = 2048,
		// Token: 0x04002360 RID: 9056
		Star = 16384,
		// Token: 0x04002361 RID: 9057
		Lights = 32768
	}
}
