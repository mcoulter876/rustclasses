using System;
using System.Collections.Generic;
using ConVar;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018FC RID: 6396
	[CreateAssetMenu(menuName = "Rust/AI/NPC voiceline db", fileName = "NPCVoicelineDB", order = 0)]
	public class NPCVoicelinesDatabase : global::BaseScriptableObject
	{
		// Token: 0x06009325 RID: 37669 RVA: 0x00345320 File Offset: 0x00343520
		public bool FindVoiceline(int index, out NPCVoiceline voiceline)
		{
			bool result;
			using (TimeWarning.New("NPCVoicelinesDatabase.FindVoiceline", 0))
			{
				if (index < 0 || index >= this.voicelines.Count)
				{
					voiceline = default(NPCVoiceline);
					if (ConVar.AI.logIssues)
					{
						Debug.LogWarning(string.Format("NPCVoicelinesDatabase.FindAudioClip - index out of range: {0} / {1}", index, this.voicelines.Count));
					}
					result = false;
				}
				else
				{
					voiceline = this.voicelines[index];
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06009326 RID: 37670 RVA: 0x003453B4 File Offset: 0x003435B4
		public bool GetVoicelinesByCategory(ENPCVoicelineCategory category, out List<NPCVoiceline> voicelinesInCategory)
		{
			bool result;
			using (TimeWarning.New("NPCVoicelinesDatabase.GetVoicelinesByCategory", 0))
			{
				if (this.categoryToVoiceline == null)
				{
					this.categoryToVoiceline = new Dictionary<ENPCVoicelineCategory, List<NPCVoiceline>>();
					foreach (NPCVoiceline npcvoiceline in this.voicelines)
					{
						List<NPCVoiceline> list;
						if (!this.categoryToVoiceline.TryGetValue(npcvoiceline.category, out list))
						{
							list = new List<NPCVoiceline>();
							this.categoryToVoiceline[npcvoiceline.category] = list;
						}
						list.Add(npcvoiceline);
					}
				}
				result = this.categoryToVoiceline.TryGetValue(category, out voicelinesInCategory);
			}
			return result;
		}

		// Token: 0x04008CB4 RID: 36020
		public List<NPCVoiceline> voicelines = new List<NPCVoiceline>();

		// Token: 0x04008CB5 RID: 36021
		private Dictionary<ENPCVoicelineCategory, List<NPCVoiceline>> categoryToVoiceline;
	}
}
