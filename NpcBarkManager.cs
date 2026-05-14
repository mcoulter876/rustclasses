using System;
using ConVar;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018EB RID: 6379
	public class NpcBarkManager : SingletonComponent<NpcBarkManager>, IServerComponent
	{
		// Token: 0x060092AC RID: 37548 RVA: 0x0034260C File Offset: 0x0034080C
		public bool CanPlay(global::BaseEntity source, NPCVoiceline voiceline)
		{
			bool result;
			using (TimeWarning.New("NpcBarkManager.CanPlay", 0))
			{
				if (source == null || voiceline.category == ENPCVoicelineCategory.None)
				{
					if (ConVar.AI.logIssues)
					{
						Debug.LogError(string.Format("NpcBarkManager: CanPlay called with null source or invalid voiceline. index: {0}", voiceline.index));
					}
					result = false;
				}
				else
				{
					double timeAsDouble = UnityEngine.Time.timeAsDouble;
					using (PooledList<ValueTuple<int, double>> pooledList = Facepunch.Pool.Get<PooledList<ValueTuple<int, double>>>())
					{
						this.voicelineHistory.GetNeighboors(source.transform.position, pooledList);
						foreach (ValueTuple<int, double> valueTuple in pooledList)
						{
							int item = valueTuple.Item1;
							double item2 = valueTuple.Item2;
							NPCVoiceline npcvoiceline;
							if (!this.voicelinesDatabase.FindVoiceline(item, out npcvoiceline))
							{
								if (ConVar.AI.logIssues)
								{
									Debug.LogError(string.Format("NpcBarkManager: CanPlay - voiceline {0} present in history not found in db.", item));
								}
							}
							else
							{
								float num = (float)(timeAsDouble - item2);
								if (voiceline.importance != ENpcVoicelineImportance.Conversation && num < 5f)
								{
									return false;
								}
								if (npcvoiceline.category == voiceline.category && voiceline.importance == ENpcVoicelineImportance.Flavour && num < 60f)
								{
									return false;
								}
								if (npcvoiceline.index == voiceline.index && num < 300f)
								{
									return false;
								}
							}
						}
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x060092AD RID: 37549 RVA: 0x003427B4 File Offset: 0x003409B4
		public void OnPlay(global::BaseEntity source, NPCVoiceline voiceline)
		{
			using (TimeWarning.New("NpcBarkManager.OnPlay", 0))
			{
				double timeAsDouble = UnityEngine.Time.timeAsDouble;
				this.voicelineHistory.Add(source.transform.position, new ValueTuple<int, double>(voiceline.index, timeAsDouble));
			}
		}

		// Token: 0x04008C42 RID: 35906
		public NPCVoicelinesDatabase voicelinesDatabase;

		// Token: 0x04008C43 RID: 35907
		private const float minTimeBetweenStarterVoicelines = 5f;

		// Token: 0x04008C44 RID: 35908
		private const float minTimeBetweenExactSameVoiceline = 300f;

		// Token: 0x04008C45 RID: 35909
		private const float minTimeBetweenStartersOfSameCategory = 60f;

		// Token: 0x04008C46 RID: 35910
		private global::SparseGrid<ValueTuple<int, double>> voicelineHistory = new global::SparseGrid<ValueTuple<int, double>>(32);
	}
}
