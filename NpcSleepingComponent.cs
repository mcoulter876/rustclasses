using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001872 RID: 6258
	public class NpcSleepingComponent : global::EntityComponent<global::BaseEntity>, global::IAISleepable, IServerComponent
	{
		// Token: 0x060090BB RID: 37051 RVA: 0x00336718 File Offset: 0x00334918
		public override void InitShared()
		{
			base.InitShared();
			this.infoZone = global::AIInformationZone.GetForPoint(base.transform.position, false);
			if (this.infoZone != null)
			{
				this.infoZone.RegisterSleepableEntity(this);
			}
		}

		// Token: 0x060090BC RID: 37052 RVA: 0x00336754 File Offset: 0x00334954
		public override void DestroyShared()
		{
			if (this.infoZone == null)
			{
				this.infoZone = global::AIInformationZone.GetForPoint(base.transform.position, true);
			}
			if (this.infoZone != null)
			{
				this.infoZone.UnregisterSleepableEntity(this);
			}
			base.DestroyShared();
		}

		// Token: 0x060090BD RID: 37053 RVA: 0x003367A8 File Offset: 0x003349A8
		bool global::IAISleepable.AllowedToSleep()
		{
			return true;
		}

		// Token: 0x060090BE RID: 37054 RVA: 0x003367AC File Offset: 0x003349AC
		void global::IAISleepable.SleepAI()
		{
			this.SetSleeping(true);
		}

		// Token: 0x060090BF RID: 37055 RVA: 0x003367B8 File Offset: 0x003349B8
		void global::IAISleepable.WakeAI()
		{
			this.SetSleeping(false);
		}

		// Token: 0x060090C0 RID: 37056 RVA: 0x003367C4 File Offset: 0x003349C4
		private void SetSleeping(bool newSleeping)
		{
			if (this.sleeping == newSleeping)
			{
				return;
			}
			this.sleeping = newSleeping;
			foreach (Component component in this.componentsToSleep)
			{
				if (!(component == null))
				{
					FSMComponent fsmcomponent = component as FSMComponent;
					if (fsmcomponent != null)
					{
						fsmcomponent.SetFsmActive(!newSleeping);
					}
					else
					{
						MonoBehaviour monoBehaviour = component as MonoBehaviour;
						if (monoBehaviour != null)
						{
							monoBehaviour.enabled = !newSleeping;
						}
					}
				}
			}
		}

		// Token: 0x04008AA9 RID: 35497
		public List<Component> componentsToSleep = new List<Component>();

		// Token: 0x04008AAA RID: 35498
		private bool sleeping;

		// Token: 0x04008AAB RID: 35499
		private global::AIInformationZone infoZone;
	}
}
