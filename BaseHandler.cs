using System;
using Facepunch;
using ProtoBuf;

namespace CompanionServer.Handlers
{
	// Token: 0x02001400 RID: 5120
	public abstract class BaseHandler<T> : IHandler, Pool.IPooled where T : class
	{
		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x0600755B RID: 30043 RVA: 0x002951A8 File Offset: 0x002933A8
		// (set) Token: 0x0600755C RID: 30044 RVA: 0x002951B0 File Offset: 0x002933B0
		private protected TokenBucketList<ulong> PlayerBuckets { protected get; private set; }

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x0600755D RID: 30045 RVA: 0x002951BC File Offset: 0x002933BC
		protected virtual double TokenCost
		{
			get
			{
				return 1.0;
			}
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x0600755E RID: 30046 RVA: 0x002951C8 File Offset: 0x002933C8
		// (set) Token: 0x0600755F RID: 30047 RVA: 0x002951D0 File Offset: 0x002933D0
		public IConnection Client { get; private set; }

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06007560 RID: 30048 RVA: 0x002951DC File Offset: 0x002933DC
		// (set) Token: 0x06007561 RID: 30049 RVA: 0x002951E4 File Offset: 0x002933E4
		public AppRequest Request { get; private set; }

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06007562 RID: 30050 RVA: 0x002951F0 File Offset: 0x002933F0
		// (set) Token: 0x06007563 RID: 30051 RVA: 0x002951F8 File Offset: 0x002933F8
		public T Proto { get; private set; }

		// Token: 0x06007564 RID: 30052 RVA: 0x00295204 File Offset: 0x00293404
		public void Initialize(TokenBucketList<ulong> playerBuckets, IConnection client, AppRequest request, T proto)
		{
			this.PlayerBuckets = playerBuckets;
			this.Client = client;
			this.Request = request;
			this.Proto = proto;
		}

		// Token: 0x06007565 RID: 30053 RVA: 0x00295224 File Offset: 0x00293424
		public virtual void EnterPool()
		{
			this.PlayerBuckets = null;
			this.Client = null;
			if (this.Request != null)
			{
				this.Request.Dispose();
				this.Request = null;
			}
			this.Proto = default(T);
		}

		// Token: 0x06007566 RID: 30054 RVA: 0x00295268 File Offset: 0x00293468
		public void LeavePool()
		{
		}

		// Token: 0x06007567 RID: 30055 RVA: 0x0029526C File Offset: 0x0029346C
		public virtual ValidationResult Validate()
		{
			return ValidationResult.Success;
		}

		// Token: 0x06007568 RID: 30056
		public abstract void Execute();

		// Token: 0x06007569 RID: 30057 RVA: 0x00295270 File Offset: 0x00293470
		protected void SendSuccess()
		{
			AppSuccess success = Pool.Get<AppSuccess>();
			AppResponse appResponse = Pool.Get<AppResponse>();
			appResponse.success = success;
			this.Send(appResponse);
		}

		// Token: 0x0600756A RID: 30058 RVA: 0x00295298 File Offset: 0x00293498
		public void SendError(string code)
		{
			AppError appError = Pool.Get<AppError>();
			appError.error = code;
			AppResponse appResponse = Pool.Get<AppResponse>();
			appResponse.error = appError;
			this.Send(appResponse);
		}

		// Token: 0x0600756B RID: 30059 RVA: 0x002952C8 File Offset: 0x002934C8
		public void SendFlag(bool value)
		{
			AppFlag appFlag = Pool.Get<AppFlag>();
			appFlag.value = value;
			AppResponse appResponse = Pool.Get<AppResponse>();
			appResponse.flag = appFlag;
			this.Send(appResponse);
		}

		// Token: 0x0600756C RID: 30060 RVA: 0x002952F8 File Offset: 0x002934F8
		protected void Send(AppResponse response)
		{
			response.seq = this.Request.seq;
			this.Client.Send(response);
		}
	}
}
