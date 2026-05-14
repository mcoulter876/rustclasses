using System;
using System.Runtime.CompilerServices;

// Token: 0x0200004D RID: 77
public interface INexusTransferTriggerController
{
	// Token: 0x0600014B RID: 331
	bool CanTransfer(global::BaseEntity entity);

	// Token: 0x0600014C RID: 332
	[return: TupleElementNames(new string[]
	{
		"Zone",
		"Method"
	})]
	ValueTuple<string, string> GetTransferDestination();
}
