using System;
using System.Text;
using Rust.UI;

// Token: 0x020003A2 RID: 930
public class NucleusInformationPanel : global::ItemInformationPanel
{
	// Token: 0x04002095 RID: 8341
	public global::InfoBar xpDisplay;

	// Token: 0x04002096 RID: 8342
	public RustText gradeLabel;

	// Token: 0x04002097 RID: 8343
	public RustText nextLevelLabel;

	// Token: 0x04002098 RID: 8344
	public static readonly Translate.Phrase GradePhrase = new Translate.Phrase("nucleus.grade", "GRADE {0}");

	// Token: 0x04002099 RID: 8345
	public static readonly Translate.Phrase XPPhrase = new Translate.Phrase("nucleus.xp", "{0} XP");

	// Token: 0x0400209A RID: 8346
	public static readonly Translate.Phrase XPRequiredPhrase = new Translate.Phrase("nucleus.required", "{0} XP REQUIRED");

	// Token: 0x0400209B RID: 8347
	public static readonly Translate.Phrase MaxPhrase = new Translate.Phrase("nucleus.max", "MAX LEVEL");

	// Token: 0x0400209C RID: 8348
	private static StringBuilder builder;
}
