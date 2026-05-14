using System;
using Facepunch;
using ProtoBuf;

namespace CompanionServer.Handlers
{
	// Token: 0x0200140A RID: 5130
	public class EntityInfo : BaseEntityHandler<AppEmpty>
	{
		// Token: 0x06007588 RID: 30088 RVA: 0x00295C9C File Offset: 0x00293E9C
		public override void Execute()
		{
			AppEntityInfo appEntityInfo = Pool.Get<AppEntityInfo>();
			appEntityInfo.type = base.Entity.Type;
			appEntityInfo.payload = Pool.Get<AppEntityPayload>();
			base.Entity.FillEntityPayload(appEntityInfo.payload);
			AppResponse appResponse = Pool.Get<AppResponse>();
			appResponse.entityInfo = appEntityInfo;
			base.Send(appResponse);
		}
	}
}
