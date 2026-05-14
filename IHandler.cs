using System;
using Facepunch;
using ProtoBuf;

namespace CompanionServer.Handlers
{
	// Token: 0x0200140C RID: 5132
	public interface IHandler : Pool.IPooled
	{
		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x0600758A RID: 30090
		AppRequest Request { get; }

		// Token: 0x0600758B RID: 30091
		ValidationResult Validate();

		// Token: 0x0600758C RID: 30092
		void Execute();

		// Token: 0x0600758D RID: 30093
		void SendError(string code);
	}
}
