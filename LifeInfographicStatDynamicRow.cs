using System;
using Rust.UI;

// Token: 0x0200116B RID: 4459
public class LifeInfographicStatDynamicRow : global::LifeInfographicStat
{
	// Token: 0x06006C5D RID: 27741 RVA: 0x0026EEBC File Offset: 0x0026D0BC
	public void SetStatName(Translate.Phrase phrase)
	{
		this.StatName.SetPhrase(phrase, Array.Empty<object>());
	}

	// Token: 0x04006391 RID: 25489
	public RustText StatName;
}
