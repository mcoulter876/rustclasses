using System;
using ProtoBuf;

namespace CompanionServer.Handlers
{
	// Token: 0x02001419 RID: 5145
	public class SetEntityValue : BaseEntityHandler<AppSetEntityValue>
	{
		// Token: 0x060075AE RID: 30126 RVA: 0x00296A64 File Offset: 0x00294C64
		public override void Execute()
		{
			global::SmartSwitch smartSwitch = base.Entity as global::SmartSwitch;
			if (smartSwitch != null)
			{
				smartSwitch.Value = base.Proto.value;
				base.SendSuccess();
				return;
			}
			base.SendError("wrong_type");
		}
	}
}
