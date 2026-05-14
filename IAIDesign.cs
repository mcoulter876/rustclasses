using System;
using ProtoBuf;

// Token: 0x0200078D RID: 1933
internal interface IAIDesign
{
	// Token: 0x06004534 RID: 17716
	void LoadAIDesign(ProtoBuf.AIDesign design, global::BasePlayer player);

	// Token: 0x06004535 RID: 17717
	void StopDesigning();

	// Token: 0x06004536 RID: 17718
	bool CanPlayerDesignAI(global::BasePlayer player);
}
