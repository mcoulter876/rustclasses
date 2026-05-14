using System;

// Token: 0x020004D9 RID: 1241
public class UnderwaterDweller : global::HumanNPC
{
	// Token: 0x1700042B RID: 1067
	// (get) Token: 0x06003B08 RID: 15112 RVA: 0x0016BC04 File Offset: 0x00169E04
	public override string displayName
	{
		get
		{
			return global::UnderwaterDweller.UnderwaterDwellerName.translated;
		}
	}

	// Token: 0x04002676 RID: 9846
	public static readonly Translate.Phrase UnderwaterDwellerName = new Translate.Phrase("npc_underwaterdweller", "Underwater Dweller");
}
