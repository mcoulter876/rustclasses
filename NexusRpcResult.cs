using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf.Nexus;

// Token: 0x02000F78 RID: 3960
public class NexusRpcResult : IDisposable, Pool.IPooled
{
	// Token: 0x060067F9 RID: 26617 RVA: 0x00259C84 File Offset: 0x00257E84
	public NexusRpcResult()
	{
		this.Responses = new Dictionary<string, Response>(StringComparer.InvariantCultureIgnoreCase);
	}

	// Token: 0x060067FA RID: 26618 RVA: 0x00259C9C File Offset: 0x00257E9C
	public void Dispose()
	{
		global::NexusRpcResult nexusRpcResult = this;
		Pool.Free<global::NexusRpcResult>(ref nexusRpcResult);
	}

	// Token: 0x060067FB RID: 26619 RVA: 0x00259CB4 File Offset: 0x00257EB4
	public void EnterPool()
	{
		foreach (KeyValuePair<string, Response> keyValuePair in this.Responses)
		{
			keyValuePair.Value.Dispose();
		}
		this.Responses.Clear();
	}

	// Token: 0x060067FC RID: 26620 RVA: 0x00259D18 File Offset: 0x00257F18
	public void LeavePool()
	{
	}

	// Token: 0x04005814 RID: 22548
	public readonly Dictionary<string, Response> Responses;
}
