using System;
using Facepunch;
using Facepunch.Nexus;
using Facepunch.Nexus.Models;
using ProtoBuf.Nexus;
using UnityEngine;

namespace Rust.Nexus.Handlers
{
	// Token: 0x020017E9 RID: 6121
	public abstract class BaseNexusRequestHandler<T> : INexusRequestHandler, Pool.IPooled where T : class
	{
		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x06008E61 RID: 36449 RVA: 0x00329E54 File Offset: 0x00328054
		// (set) Token: 0x06008E62 RID: 36450 RVA: 0x00329E5C File Offset: 0x0032805C
		private protected NexusZoneDetails FromZone { protected get; private set; }

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06008E63 RID: 36451 RVA: 0x00329E68 File Offset: 0x00328068
		// (set) Token: 0x06008E64 RID: 36452 RVA: 0x00329E70 File Offset: 0x00328070
		private protected Uuid RequestId { protected get; private set; }

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06008E65 RID: 36453 RVA: 0x00329E7C File Offset: 0x0032807C
		// (set) Token: 0x06008E66 RID: 36454 RVA: 0x00329E84 File Offset: 0x00328084
		private protected T Request { protected get; private set; }

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x06008E67 RID: 36455 RVA: 0x00329E90 File Offset: 0x00328090
		// (set) Token: 0x06008E68 RID: 36456 RVA: 0x00329E98 File Offset: 0x00328098
		public Response Response { get; private set; }

		// Token: 0x06008E69 RID: 36457 RVA: 0x00329EA4 File Offset: 0x003280A4
		public void Initialize(NexusZoneDetails fromZone, Uuid id, bool fireAndForget, T request)
		{
			this.FromZone = fromZone;
			this.RequestId = id;
			this.Request = request;
			this._fireAndForget = fireAndForget;
		}

		// Token: 0x06008E6A RID: 36458 RVA: 0x00329EC4 File Offset: 0x003280C4
		public void EnterPool()
		{
			this.FromZone = null;
			this.RequestId = Uuid.Empty;
			this.Request = default(T);
			this.Response = null;
			this._fireAndForget = false;
			this.Reset();
		}

		// Token: 0x06008E6B RID: 36459 RVA: 0x00329F08 File Offset: 0x00328108
		public void LeavePool()
		{
		}

		// Token: 0x06008E6C RID: 36460 RVA: 0x00329F0C File Offset: 0x0032810C
		public void Execute()
		{
			try
			{
				this.Handle();
				if (this.Response == null)
				{
					this.SendSuccess();
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				if (this.Response != null)
				{
					Debug.LogError("Nexus RPC handler threw an exception but already sent a response!");
				}
				else
				{
					this.SendError(ex.Message);
				}
			}
		}

		// Token: 0x06008E6D RID: 36461
		protected abstract void Handle();

		// Token: 0x06008E6E RID: 36462 RVA: 0x00329F68 File Offset: 0x00328168
		protected virtual void Reset()
		{
		}

		// Token: 0x06008E6F RID: 36463 RVA: 0x00329F6C File Offset: 0x0032816C
		protected void SendSuccess()
		{
			this.SendResult(true);
		}

		// Token: 0x06008E70 RID: 36464 RVA: 0x00329F78 File Offset: 0x00328178
		protected void SendSuccess(Response response)
		{
			this.SendResult(true, response);
		}

		// Token: 0x06008E71 RID: 36465 RVA: 0x00329F84 File Offset: 0x00328184
		protected void SendResult(bool success)
		{
			this.SendResult(success, BaseNexusRequestHandler<T>.NewResponse());
		}

		// Token: 0x06008E72 RID: 36466 RVA: 0x00329F94 File Offset: 0x00328194
		protected void SendResult(bool success, Response response)
		{
			if (this._fireAndForget)
			{
				response.Dispose();
				return;
			}
			if (this.Response != null)
			{
				response.Dispose();
				throw new InvalidOperationException("Already sent a response for this nexus RPC invocation!");
			}
			response.id = this.RequestId;
			response.status = Pool.Get<Status>();
			response.status.success = success;
			this.Response = response;
		}

		// Token: 0x06008E73 RID: 36467 RVA: 0x00329FF4 File Offset: 0x003281F4
		protected void SendError(string message)
		{
			if (this._fireAndForget)
			{
				return;
			}
			if (this.Response != null)
			{
				throw new InvalidOperationException("Already sent a response for this nexus RPC invocation!");
			}
			Response response = Pool.Get<Response>();
			response.id = this.RequestId;
			response.status = Pool.Get<Status>();
			response.status.success = false;
			response.status.errorMessage = message;
			this.Response = response;
		}

		// Token: 0x06008E74 RID: 36468 RVA: 0x0032A05C File Offset: 0x0032825C
		protected static Response NewResponse()
		{
			return Pool.Get<Response>();
		}

		// Token: 0x04008832 RID: 34866
		private bool _fireAndForget;
	}
}
