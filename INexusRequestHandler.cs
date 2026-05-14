using System;
using Facepunch;
using ProtoBuf.Nexus;

namespace Rust.Nexus.Handlers
{
	// Token: 0x020017E8 RID: 6120
	public interface INexusRequestHandler : Pool.IPooled
	{
		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06008E5F RID: 36447
		Response Response { get; }

		// Token: 0x06008E60 RID: 36448
		void Execute();
	}
}
