using System;
using ConVar;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018B7 RID: 6327
	[Serializable]
	public class State_WolfHurt : State_Hurt
	{
		// Token: 0x060091CF RID: 37327 RVA: 0x0033EDE8 File Offset: 0x0033CFE8
		public override EFSMStateStatus OnStateEnter()
		{
			EFSMStateStatus result = base.OnStateEnter();
			global::BaseEntity target;
			if (!base.Senses.FindTarget(out target))
			{
				if (ConVar.AI.logIssues)
				{
					Debug.LogWarning("Got attacked but couldn't find a target");
				}
				return result;
			}
			using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
			{
				base.Senses.GetInitialAllies(pooledList);
				foreach (global::BaseEntity baseEntity in pooledList)
				{
					baseEntity.GetComponent<Wolf2FSM>().Intimidate(target);
				}
			}
			return result;
		}
	}
}
