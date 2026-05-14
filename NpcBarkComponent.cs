using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200184C RID: 6220
	public class NpcBarkComponent : global::EntityComponent<global::BaseEntity>
	{
		// Token: 0x06009000 RID: 36864 RVA: 0x00330FC8 File Offset: 0x0032F1C8
		public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
		{
			using (TimeWarning.New("NpcBarkComponent.OnRpcMessage", 0))
			{
			}
			return base.OnRpcMessage(player, rpc, msg);
		}

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06009001 RID: 36865 RVA: 0x00331008 File Offset: 0x0032F208
		private SenseComponent SenseComponent
		{
			get
			{
				SenseComponent result;
				if ((result = this._senseComponent) == null)
				{
					result = (this._senseComponent = base.baseEntity.GetComponent<SenseComponent>());
				}
				return result;
			}
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06009002 RID: 36866 RVA: 0x00331034 File Offset: 0x0032F234
		private NpcZoneComponent NpcZoneComponent
		{
			get
			{
				NpcZoneComponent result;
				if ((result = this._npcZoneComponent) == null)
				{
					result = (this._npcZoneComponent = base.baseEntity.GetComponent<NpcZoneComponent>());
				}
				return result;
			}
		}

		// Token: 0x06009003 RID: 36867 RVA: 0x00331060 File Offset: 0x0032F260
		public bool PlayVoicelineFromCategory(ENPCVoicelineCategory category, global::BaseEntity targetAlly = null)
		{
			bool result;
			using (TimeWarning.New("NpcBarkComponent.PlayVoicelineFromCategory", 0))
			{
				List<NPCVoiceline> list;
				if (!ConVar.AI.npcBarksEnabled)
				{
					result = false;
				}
				else if (!this.VoicelinesDatabase.GetVoicelinesByCategory(category, out list) || list.Count == 0)
				{
					result = false;
				}
				else
				{
					using (PooledList<int> pooledList = Facepunch.Pool.Get<PooledList<int>>())
					{
						for (int i = 0; i < list.Count; i++)
						{
							pooledList.Add(i);
						}
						pooledList.Shuffle((uint)Environment.TickCount);
						NPCVoiceline? npcvoiceline = null;
						int num = 0;
						foreach (int index in pooledList)
						{
							NPCVoiceline npcvoiceline2 = list[index];
							if (npcvoiceline2.importance == ENpcVoicelineImportance.Conversation)
							{
								num++;
							}
							else if (npcvoiceline == null && SingletonComponent<NpcBarkManager>.Instance.CanPlay(base.baseEntity, npcvoiceline2))
							{
								npcvoiceline = new NPCVoiceline?(npcvoiceline2);
							}
						}
						if (npcvoiceline == null)
						{
							result = false;
						}
						else if (num == 0 && !npcvoiceline.Value.allowOkResponse)
						{
							result = this.PlayVoiceline(npcvoiceline.Value, true);
						}
						else
						{
							NPCVoiceline? npcvoiceline3 = null;
							if (num > 0)
							{
								pooledList.Shuffle((uint)Environment.TickCount);
								foreach (int index2 in pooledList)
								{
									NPCVoiceline npcvoiceline4 = list[index2];
									if (npcvoiceline4.importance == ENpcVoicelineImportance.Conversation && SingletonComponent<NpcBarkManager>.Instance.CanPlay(base.baseEntity, npcvoiceline4))
									{
										npcvoiceline3 = new NPCVoiceline?(npcvoiceline4);
										break;
									}
								}
							}
							if (npcvoiceline3 == null)
							{
								if (!this.VoicelinesDatabase.GetVoicelinesByCategory(ENPCVoicelineCategory.Ok, out list))
								{
									return false;
								}
								pooledList.Clear();
								for (int j = 0; j < list.Count; j++)
								{
									pooledList.Add(j);
								}
								pooledList.Shuffle((uint)Environment.TickCount);
								foreach (int index3 in pooledList)
								{
									NPCVoiceline npcvoiceline5 = list[index3];
									if (SingletonComponent<NpcBarkManager>.Instance.CanPlay(base.baseEntity, npcvoiceline5))
									{
										npcvoiceline3 = new NPCVoiceline?(npcvoiceline5);
										break;
									}
								}
							}
							if (npcvoiceline3 == null)
							{
								result = false;
							}
							else
							{
								result = this.PlayConversation(npcvoiceline.Value, npcvoiceline3.Value, targetAlly);
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06009004 RID: 36868 RVA: 0x00331360 File Offset: 0x0032F560
		private bool PlayConversation(NPCVoiceline starter, NPCVoiceline response, global::BaseEntity targetAlly = null)
		{
			if (!ConVar.AI.npcBarksEnabled)
			{
				return false;
			}
			if (targetAlly == null && !NpcPushHelper.FindBestPartner(base.baseEntity.transform.position, this.SenseComponent, this.NpcZoneComponent, out targetAlly, 50f))
			{
				return false;
			}
			if (targetAlly == null)
			{
				Debug.LogError(string.Format("NpcBarkComponent.PlayConversation - {0} found invalid ally for conversation response: {1} > {2}", base.baseEntity, starter.text, response.text));
				return false;
			}
			NpcBarkComponent npcBarkComponent;
			if (!targetAlly.TryGetComponent<NpcBarkComponent>(out npcBarkComponent))
			{
				Debug.LogError(string.Format("NpcBarkComponent.PlayConversation - {0}'s ally {1} has no NpcBarkComponent to play conversation response after playing starter: {2} > {3}", new object[]
				{
					base.baseEntity,
					targetAlly,
					starter.text,
					response.text
				}));
				return false;
			}
			if (starter.duration == 0f)
			{
				Debug.LogError(string.Format("NpcBarkComponent.PlayConversation - {0} is trying to say something with a duration of 0: {1}", base.baseEntity, starter.text));
				return false;
			}
			if (!starter.otherNpcShouldSpeakFirst)
			{
				if (!this.PlayVoiceline(starter, true))
				{
					return false;
				}
				npcBarkComponent.PlayConversationResponse(response, starter.duration + 0.25f);
				return true;
			}
			else
			{
				if (!npcBarkComponent.PlayVoiceline(starter, true))
				{
					return false;
				}
				this.PlayConversationResponse(response, starter.duration + 0.25f);
				return true;
			}
		}

		// Token: 0x06009005 RID: 36869 RVA: 0x0033148C File Offset: 0x0032F68C
		private bool PlayVoiceline(NPCVoiceline voiceline, bool setCooldown = true)
		{
			if (!SingletonComponent<NpcBarkManager>.Instance.CanPlay(base.baseEntity, voiceline))
			{
				return false;
			}
			base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("CL_PlayBark"), voiceline.index);
			if (setCooldown)
			{
				SingletonComponent<NpcBarkManager>.Instance.OnPlay(base.baseEntity, voiceline);
			}
			return true;
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06009006 RID: 36870 RVA: 0x003314E0 File Offset: 0x0032F6E0
		// (set) Token: 0x06009007 RID: 36871 RVA: 0x0033151C File Offset: 0x0032F71C
		private double LastTickTime
		{
			get
			{
				double num = this._lastTickTime.GetValueOrDefault();
				if (this._lastTickTime == null)
				{
					num = UnityEngine.Time.timeAsDouble;
					this._lastTickTime = new double?(num);
					return num;
				}
				return num;
			}
			set
			{
				this._lastTickTime = new double?(value);
			}
		}

		// Token: 0x06009008 RID: 36872 RVA: 0x0033152C File Offset: 0x0032F72C
		private void PlayConversationResponse(NPCVoiceline voiceline, float delay)
		{
			this.conversationResponse = new NPCVoiceline?(voiceline);
			this.timeBeforeConversationResponse = delay;
		}

		// Token: 0x06009009 RID: 36873 RVA: 0x00331544 File Offset: 0x0032F744
		public void Tick()
		{
			using (TimeWarning.New("NpcBarkComponent.Tick", 0))
			{
				if (ConVar.AI.npcBarksEnabled)
				{
					float num = (float)(UnityEngine.Time.timeAsDouble - this.LastTickTime);
					this.LastTickTime = UnityEngine.Time.timeAsDouble;
					if (this.conversationResponse != null)
					{
						this.timeBeforeConversationResponse -= num;
						if (this.timeBeforeConversationResponse <= 0f)
						{
							this.PlayVoiceline(this.conversationResponse.Value, false);
							this.timeBeforeConversationResponse = 0f;
							this.conversationResponse = null;
						}
					}
				}
			}
		}

		// Token: 0x04008A09 RID: 35337
		public NPCVoicelinesDatabase VoicelinesDatabase;

		// Token: 0x04008A0A RID: 35338
		private const float maxConversationDistance = 50f;

		// Token: 0x04008A0B RID: 35339
		private SenseComponent _senseComponent;

		// Token: 0x04008A0C RID: 35340
		private NpcZoneComponent _npcZoneComponent;

		// Token: 0x04008A0D RID: 35341
		private double? _lastTickTime;

		// Token: 0x04008A0E RID: 35342
		private float timeBeforeConversationResponse;

		// Token: 0x04008A0F RID: 35343
		private NPCVoiceline? conversationResponse;
	}
}
