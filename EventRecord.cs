using System;
using System.Collections.Generic;
using System.IO;
using Cysharp.Text;
using Newtonsoft.Json;
using UnityEngine;

namespace Facepunch.Rust
{
	// Token: 0x0200163D RID: 5693
	public class EventRecord : Pool.IPooled
	{
		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06007F64 RID: 32612 RVA: 0x002CEC50 File Offset: 0x002CCE50
		// (set) Token: 0x06007F65 RID: 32613 RVA: 0x002CEC58 File Offset: 0x002CCE58
		public string EventType { get; private set; }

		// Token: 0x06007F67 RID: 32615 RVA: 0x002CEC78 File Offset: 0x002CCE78
		public void EnterPool()
		{
			this.Timestamp = default(DateTime);
			this.EventType = null;
			this.IsServer = false;
			foreach (EventRecordField eventRecordField in this.Data)
			{
				MemoryStream bytes = eventRecordField.Bytes;
				if (bytes != null)
				{
					Pool.FreeUnmanaged(ref bytes);
				}
			}
			this.Data.Clear();
		}

		// Token: 0x06007F68 RID: 32616 RVA: 0x002CECF8 File Offset: 0x002CCEF8
		public void LeavePool()
		{
		}

		// Token: 0x06007F69 RID: 32617 RVA: 0x002CECFC File Offset: 0x002CCEFC
		public static EventRecord CSV()
		{
			EventRecord eventRecord = Pool.Get<EventRecord>();
			eventRecord.IsServer = true;
			eventRecord.TimesCreated++;
			return eventRecord;
		}

		// Token: 0x06007F6A RID: 32618 RVA: 0x002CED18 File Offset: 0x002CCF18
		public static EventRecord New(string type, bool isServer = true)
		{
			EventRecord eventRecord = Pool.Get<EventRecord>();
			eventRecord.EventType = type;
			eventRecord.AddField("type", type);
			eventRecord.AddField("guid", Guid.NewGuid());
			BuildInfo buildInfo = BuildInfo.Current;
			bool flag = (buildInfo.Scm.Branch != null && buildInfo.Scm.Branch == "experimental/release") || buildInfo.Scm.Branch == "release";
			bool isEditor = Application.isEditor;
			string value = (flag && !isEditor) ? "release" : (isEditor ? "editor" : "staging");
			eventRecord.AddField("environment", value);
			eventRecord.IsServer = isServer;
			if (isServer && global::SaveRestore.WipeId != null)
			{
				eventRecord.AddField("wipe_id", global::SaveRestore.WipeId);
			}
			eventRecord.AddField("frame_count", global::ServerMgr.FrameCount);
			eventRecord.Timestamp = DateTime.UtcNow;
			eventRecord.TimesCreated++;
			return eventRecord;
		}

		// Token: 0x06007F6B RID: 32619 RVA: 0x002CEE10 File Offset: 0x002CD010
		public EventRecord AddObject(string key, object data)
		{
			if (data == null)
			{
				return this;
			}
			this.Data.Add(new EventRecordField(key)
			{
				String = JsonConvert.SerializeObject(data),
				IsObject = true
			});
			return this;
		}

		// Token: 0x06007F6C RID: 32620 RVA: 0x002CEE4C File Offset: 0x002CD04C
		public EventRecord SetTimestamp(DateTime timestamp)
		{
			this.Timestamp = timestamp;
			return this;
		}

		// Token: 0x06007F6D RID: 32621 RVA: 0x002CEE58 File Offset: 0x002CD058
		public EventRecord AddField(string key, DateTime time)
		{
			this.Data.Add(new EventRecordField(key)
			{
				DateTime = time
			});
			return this;
		}

		// Token: 0x06007F6E RID: 32622 RVA: 0x002CEE84 File Offset: 0x002CD084
		public EventRecord AddField(string key, bool value)
		{
			this.Data.Add(new EventRecordField(key)
			{
				String = (value ? "true" : "false")
			});
			return this;
		}

		// Token: 0x06007F6F RID: 32623 RVA: 0x002CEEBC File Offset: 0x002CD0BC
		public EventRecord AddField(string key, string value)
		{
			this.Data.Add(new EventRecordField(key)
			{
				String = value
			});
			return this;
		}

		// Token: 0x06007F70 RID: 32624 RVA: 0x002CEEE8 File Offset: 0x002CD0E8
		public EventRecord AddField(string key, byte value)
		{
			return this.AddField(key, (int)value);
		}

		// Token: 0x06007F71 RID: 32625 RVA: 0x002CEEF4 File Offset: 0x002CD0F4
		public EventRecord AddField(string key, sbyte value)
		{
			return this.AddField(key, (int)value);
		}

		// Token: 0x06007F72 RID: 32626 RVA: 0x002CEF00 File Offset: 0x002CD100
		public EventRecord AddField(string key, short value)
		{
			return this.AddField(key, (int)value);
		}

		// Token: 0x06007F73 RID: 32627 RVA: 0x002CEF0C File Offset: 0x002CD10C
		public EventRecord AddField(string key, ushort value)
		{
			return this.AddField(key, (int)value);
		}

		// Token: 0x06007F74 RID: 32628 RVA: 0x002CEF18 File Offset: 0x002CD118
		public EventRecord AddField(string key, int value)
		{
			return this.AddField(key, (long)value);
		}

		// Token: 0x06007F75 RID: 32629 RVA: 0x002CEF24 File Offset: 0x002CD124
		public EventRecord AddField(string key, uint value)
		{
			return this.AddField(key, (long)((ulong)value));
		}

		// Token: 0x06007F76 RID: 32630 RVA: 0x002CEF30 File Offset: 0x002CD130
		public EventRecord AddField(string key, ulong value)
		{
			return this.AddField(key, (long)value);
		}

		// Token: 0x06007F77 RID: 32631 RVA: 0x002CEF3C File Offset: 0x002CD13C
		[Obsolete("Char not supported, either cast to int or string", true)]
		public EventRecord AddField(string key, char value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06007F78 RID: 32632 RVA: 0x002CEF44 File Offset: 0x002CD144
		public EventRecord AddField(string key, float value)
		{
			return this.AddField(key, (double)value);
		}

		// Token: 0x06007F79 RID: 32633 RVA: 0x002CEF50 File Offset: 0x002CD150
		public EventRecord AddField(string key, long value)
		{
			this.Data.Add(new EventRecordField(key)
			{
				Number = new long?(value)
			});
			return this;
		}

		// Token: 0x06007F7A RID: 32634 RVA: 0x002CEF80 File Offset: 0x002CD180
		public EventRecord AddField(string key, double value)
		{
			this.Data.Add(new EventRecordField(key)
			{
				Float = new double?(value)
			});
			return this;
		}

		// Token: 0x06007F7B RID: 32635 RVA: 0x002CEFB0 File Offset: 0x002CD1B0
		public EventRecord AddField(string key, TimeSpan value)
		{
			this.Data.Add(new EventRecordField(key)
			{
				Number = new long?(value.Ticks * EventRecord.NSPerTick)
			});
			return this;
		}

		// Token: 0x06007F7C RID: 32636 RVA: 0x002CEFEC File Offset: 0x002CD1EC
		public EventRecord AddLegacyTimespan(string key, TimeSpan value)
		{
			this.Data.Add(new EventRecordField(key)
			{
				Float = new double?(value.TotalSeconds)
			});
			return this;
		}

		// Token: 0x06007F7D RID: 32637 RVA: 0x002CF024 File Offset: 0x002CD224
		public EventRecord AddField(string key, Guid value)
		{
			this.Data.Add(new EventRecordField(key)
			{
				Guid = new Guid?(value)
			});
			return this;
		}

		// Token: 0x06007F7E RID: 32638 RVA: 0x002CF054 File Offset: 0x002CD254
		public EventRecord AddField(string key, Vector3 value)
		{
			this.Data.Add(new EventRecordField(key)
			{
				Vector = new Vector3?(value)
			});
			return this;
		}

		// Token: 0x06007F7F RID: 32639 RVA: 0x002CF084 File Offset: 0x002CD284
		public EventRecord AddField(string key, string key2, byte[] bytes)
		{
			EventRecordField eventRecordField = new EventRecordField(key, key2)
			{
				Bytes = Pool.Get<MemoryStream>()
			};
			eventRecordField.Bytes.Write(bytes);
			this.Data.Add(eventRecordField);
			return this;
		}

		// Token: 0x06007F80 RID: 32640 RVA: 0x002CF0C4 File Offset: 0x002CD2C4
		public EventRecord AddField(string key, string key2, MemoryStream bytes)
		{
			EventRecordField eventRecordField = new EventRecordField(key, key2)
			{
				Bytes = Pool.Get<MemoryStream>()
			};
			eventRecordField.Bytes.Write(bytes.GetBuffer(), (int)bytes.Position, (int)bytes.Length);
			this.Data.Add(eventRecordField);
			return this;
		}

		// Token: 0x06007F81 RID: 32641 RVA: 0x002CF114 File Offset: 0x002CD314
		public EventRecord AddField(string key, global::BaseNetworkable entity)
		{
			if (entity == null || entity.net == null)
			{
				return this;
			}
			global::BasePlayer basePlayer = entity as global::BasePlayer;
			if (basePlayer != null && !basePlayer.IsNpc && !basePlayer.IsBot)
			{
				string userWipeId = SingletonComponent<global::ServerMgr>.Instance.persistance.GetUserWipeId(basePlayer.userID);
				this.AddField(key, "_userid", userWipeId);
				this.AddField(key, "_steamid", basePlayer.UserIDString);
				this.AddField(key, "_modelstate", (basePlayer.modelStateTick ?? basePlayer.modelState).flags);
				this.AddField(key, "_tickViewAngles", basePlayer.tickViewAngles);
				this.AddField(key, "_mouse_delta", basePlayer.tickMouseDelta);
				this.AddField(key, "_heldentity", (basePlayer.GetHeldEntity() != null) ? basePlayer.GetHeldEntity().ShortPrefabName : "");
				this.AddField(key, "_mounted", basePlayer.GetMounted());
				this.AddField(key, "_parented", basePlayer.HasParent());
				if (basePlayer.IsAdmin || basePlayer.IsDeveloper)
				{
					this.AddField(key, "_admin", true);
				}
			}
			global::BaseEntity baseEntity = entity as global::BaseEntity;
			if (baseEntity != null && baseEntity.skinID != 0UL)
			{
				this.AddField(key, "_skin", baseEntity.skinID);
			}
			global::BaseProjectile baseProjectile = entity as global::BaseProjectile;
			if (baseProjectile != null)
			{
				global::Item item = baseProjectile.GetItem();
				if (item != null)
				{
					global::ItemContainer contents = item.contents;
					int? num;
					if (contents == null)
					{
						num = null;
					}
					else
					{
						List<global::Item> itemList = contents.itemList;
						num = ((itemList != null) ? new int?(itemList.Count) : null);
					}
					int? num2 = num;
					if (num2.GetValueOrDefault() > 0)
					{
						List<string> list = Pool.Get<List<string>>();
						foreach (global::Item item2 in item.contents.itemList)
						{
							list.Add(item2.info.shortname);
						}
						this.AddObject(key + "_inventory", list);
						Pool.FreeUnmanaged<string>(ref list);
					}
				}
			}
			global::DroppedItem droppedItem = entity as global::DroppedItem;
			if (droppedItem != null && droppedItem.DroppedTime != default(DateTime) && droppedItem.DroppedTime >= DateTime.UnixEpoch)
			{
				string userWipeId2 = SingletonComponent<global::ServerMgr>.Instance.persistance.GetUserWipeId(droppedItem.DroppedBy);
				this.AddField("dropped_at", droppedItem.DroppedTime.ToUnixTimeMilliseconds());
				this.AddField("dropped_by", userWipeId2);
				this.AddField("dropped_by_steam_id", droppedItem.DroppedBy);
			}
			global::Door door = entity as global::Door;
			if (door != null)
			{
				this.AddField(key, "_building_id", door.buildingID);
			}
			global::CodeLock codeLock = entity as global::CodeLock;
			if (codeLock != null && codeLock.GetParentEntity() != null)
			{
				global::DecayEntity decayEntity = codeLock.GetParentEntity() as global::DecayEntity;
				if (decayEntity != null)
				{
					this.AddField("parent", decayEntity);
				}
			}
			global::BuildingBlock buildingBlock = entity as global::BuildingBlock;
			if (buildingBlock != null)
			{
				this.AddField(key, "_grade", (int)buildingBlock.grade);
				this.AddField(key, "_building_id", (int)buildingBlock.buildingID);
			}
			this.AddField(key, "_prefab", entity.ShortPrefabName);
			Transform transform = entity.transform;
			this.AddField(key, "_pos", transform.position);
			this.AddField(key, "_rot", transform.rotation.eulerAngles);
			this.AddField(key, "_id", entity.net.ID.Value);
			return this;
		}

		// Token: 0x06007F82 RID: 32642 RVA: 0x002CF4D8 File Offset: 0x002CD6D8
		public EventRecord AddShortEntityField(string key, global::BaseEntity ent, bool includePos)
		{
			if (ent == null || ent.net == null)
			{
				return this;
			}
			this.AddField(key, "_id", ent.net.ID.Value);
			this.AddField(key, "_prefab_id", ent.prefabID);
			if (includePos)
			{
				Transform transform = ent.transform;
				this.AddField(key, "_pos", transform.position);
				this.AddField(key, "_rot", transform.rotation.eulerAngles);
			}
			return this;
		}

		// Token: 0x06007F83 RID: 32643 RVA: 0x002CF564 File Offset: 0x002CD764
		public EventRecord AddField(string key, global::Item item)
		{
			if (item == null)
			{
				return this;
			}
			this.AddField(key, "_name", item.info.shortname);
			this.AddField(key, "_amount", item.amount);
			this.AddField(key, "_skin", item.skin);
			this.AddField(key, "_condition", item.conditionNormalized);
			return this;
		}

		// Token: 0x06007F84 RID: 32644 RVA: 0x002CF5C8 File Offset: 0x002CD7C8
		public void MarkSubmitted()
		{
			this.TimesSubmitted++;
			if (this.TimesCreated != this.TimesSubmitted)
			{
				Debug.LogError(string.Format("EventRecord pooling error: event has been submitted ({0}) a different amount of times than it was created ({1})", this.TimesSubmitted, this.TimesCreated));
				return;
			}
		}

		// Token: 0x06007F85 RID: 32645 RVA: 0x002CF618 File Offset: 0x002CD818
		public void Submit()
		{
			if (Analytics.UseV2)
			{
				if (this.IsServer)
				{
					Analytics.AzureWebInterface.GameplayEventsTableServer.Append(this);
					if (Analytics.AzureWebInterface.server.GameplayBulkUploader.NeedsCreation())
					{
						Analytics.AzureWebInterface.server.GameplayBulkUploader = null;
						return;
					}
				}
			}
			else if (this.IsServer)
			{
				Analytics.AzureWebInterface.server.EnqueueEvent(this);
			}
		}

		// Token: 0x06007F86 RID: 32646 RVA: 0x002CF670 File Offset: 0x002CD870
		public void SerializeAsCSV(ref Utf8ValueStringBuilder writer)
		{
			if (this.Data.Count == 0)
			{
				return;
			}
			bool flag = false;
			foreach (EventRecordField eventRecordField in this.Data)
			{
				if (flag)
				{
					writer.Append(',');
				}
				else
				{
					flag = true;
				}
				writer.Append('"');
				eventRecordField.Serialize(ref writer, AnalyticsDocumentMode.CSV);
				writer.Append('"');
			}
		}

		// Token: 0x06007F87 RID: 32647 RVA: 0x002CF6F4 File Offset: 0x002CD8F4
		public void SerializeAsJson(ref Utf8ValueStringBuilder writer, bool useDataObject = true)
		{
			writer.Append("{\"Timestamp\":\"");
			writer.Append(this.Timestamp, StandardFormats.DateTime_ISO);
			bool flag = false;
			if (useDataObject)
			{
				writer.Append("\",\"Data\":{");
			}
			else
			{
				writer.Append("\"");
				flag = true;
			}
			foreach (EventRecordField eventRecordField in this.Data)
			{
				if (flag)
				{
					writer.Append(',');
				}
				else
				{
					flag = true;
				}
				writer.Append("\"");
				writer.Append(eventRecordField.Key1);
				if (eventRecordField.Key2 != null)
				{
					writer.Append(eventRecordField.Key2);
				}
				writer.Append("\":");
				if (!eventRecordField.IsObject)
				{
					writer.Append('"');
				}
				eventRecordField.Serialize(ref writer, AnalyticsDocumentMode.JSON);
				if (!eventRecordField.IsObject)
				{
					writer.Append("\"");
				}
			}
			if (useDataObject)
			{
				writer.Append('}');
			}
			writer.Append('}');
		}

		// Token: 0x06007F88 RID: 32648 RVA: 0x002CF804 File Offset: 0x002CDA04
		public EventRecord AddField(byte value)
		{
			return this.AddField((long)((ulong)value));
		}

		// Token: 0x06007F89 RID: 32649 RVA: 0x002CF810 File Offset: 0x002CDA10
		public EventRecord AddField(short value)
		{
			return this.AddField((long)value);
		}

		// Token: 0x06007F8A RID: 32650 RVA: 0x002CF81C File Offset: 0x002CDA1C
		public EventRecord AddField(ushort value)
		{
			return this.AddField((long)((ulong)value));
		}

		// Token: 0x06007F8B RID: 32651 RVA: 0x002CF828 File Offset: 0x002CDA28
		public EventRecord AddField(int value)
		{
			return this.AddField((long)value);
		}

		// Token: 0x06007F8C RID: 32652 RVA: 0x002CF834 File Offset: 0x002CDA34
		public EventRecord AddField(uint value)
		{
			return this.AddField((long)((ulong)value));
		}

		// Token: 0x06007F8D RID: 32653 RVA: 0x002CF840 File Offset: 0x002CDA40
		public EventRecord AddField(ulong value)
		{
			return this.AddField((long)value);
		}

		// Token: 0x06007F8E RID: 32654 RVA: 0x002CF84C File Offset: 0x002CDA4C
		public EventRecord AddField(float value)
		{
			return this.AddField((double)value);
		}

		// Token: 0x06007F8F RID: 32655 RVA: 0x002CF858 File Offset: 0x002CDA58
		[Obsolete("Char not supported, either cast to int or string")]
		public EventRecord AddField(char value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06007F90 RID: 32656 RVA: 0x002CF860 File Offset: 0x002CDA60
		public EventRecord AddField(long value)
		{
			this.Data.Add(new EventRecordField
			{
				Number = new long?(value)
			});
			return this;
		}

		// Token: 0x06007F91 RID: 32657 RVA: 0x002CF890 File Offset: 0x002CDA90
		public EventRecord AddField(double value)
		{
			this.Data.Add(new EventRecordField
			{
				Float = new double?(value)
			});
			return this;
		}

		// Token: 0x06007F92 RID: 32658 RVA: 0x002CF8C0 File Offset: 0x002CDAC0
		public EventRecord AddField(string value)
		{
			this.Data.Add(new EventRecordField
			{
				String = value
			});
			return this;
		}

		// Token: 0x06007F93 RID: 32659 RVA: 0x002CF8EC File Offset: 0x002CDAEC
		public EventRecord AddField(bool value)
		{
			this.Data.Add(new EventRecordField
			{
				String = (value ? "true" : "false")
			});
			return this;
		}

		// Token: 0x06007F94 RID: 32660 RVA: 0x002CF924 File Offset: 0x002CDB24
		public EventRecord AddField(DateTime value)
		{
			this.Data.Add(new EventRecordField
			{
				DateTime = value
			});
			return this;
		}

		// Token: 0x06007F95 RID: 32661 RVA: 0x002CF950 File Offset: 0x002CDB50
		public EventRecord AddField(TimeSpan value)
		{
			this.Data.Add(new EventRecordField
			{
				Number = new long?(value.Ticks * EventRecord.NSPerTick)
			});
			return this;
		}

		// Token: 0x06007F96 RID: 32662 RVA: 0x002CF98C File Offset: 0x002CDB8C
		public EventRecord AddField(Guid value)
		{
			this.Data.Add(new EventRecordField
			{
				Guid = new Guid?(value)
			});
			return this;
		}

		// Token: 0x06007F97 RID: 32663 RVA: 0x002CF9BC File Offset: 0x002CDBBC
		public EventRecord AddField(Vector3 vector)
		{
			this.Data.Add(new EventRecordField
			{
				Vector = new Vector3?(vector)
			});
			return this;
		}

		// Token: 0x06007F98 RID: 32664 RVA: 0x002CF9EC File Offset: 0x002CDBEC
		public EventRecord AddField(byte[] bytes)
		{
			return this.AddField(null, null, bytes);
		}

		// Token: 0x06007F99 RID: 32665 RVA: 0x002CF9F8 File Offset: 0x002CDBF8
		public EventRecord AddField(MemoryStream bytes)
		{
			return this.AddField(null, null, bytes);
		}

		// Token: 0x06007F9A RID: 32666 RVA: 0x002CFA04 File Offset: 0x002CDC04
		public EventRecord AddField(string key1, string key2, byte value)
		{
			return this.AddField(key1, key2, (long)((ulong)value));
		}

		// Token: 0x06007F9B RID: 32667 RVA: 0x002CFA10 File Offset: 0x002CDC10
		public EventRecord AddField(string key1, string key2, short value)
		{
			return this.AddField(key1, key2, (long)value);
		}

		// Token: 0x06007F9C RID: 32668 RVA: 0x002CFA1C File Offset: 0x002CDC1C
		public EventRecord AddField(string key1, string key2, ushort value)
		{
			return this.AddField(key1, key2, (long)((ulong)value));
		}

		// Token: 0x06007F9D RID: 32669 RVA: 0x002CFA28 File Offset: 0x002CDC28
		public EventRecord AddField(string key1, string key2, int value)
		{
			return this.AddField(key1, key2, (long)value);
		}

		// Token: 0x06007F9E RID: 32670 RVA: 0x002CFA34 File Offset: 0x002CDC34
		public EventRecord AddField(string key1, string key2, uint value)
		{
			return this.AddField(key1, key2, (long)((ulong)value));
		}

		// Token: 0x06007F9F RID: 32671 RVA: 0x002CFA40 File Offset: 0x002CDC40
		public EventRecord AddField(string key1, string key2, ulong value)
		{
			return this.AddField(key1, key2, (long)value);
		}

		// Token: 0x06007FA0 RID: 32672 RVA: 0x002CFA4C File Offset: 0x002CDC4C
		public EventRecord AddField(string key1, string key2, float value)
		{
			return this.AddField(key1, key2, (double)value);
		}

		// Token: 0x06007FA1 RID: 32673 RVA: 0x002CFA58 File Offset: 0x002CDC58
		[Obsolete("Char not supported, either cast to int or string")]
		public EventRecord AddField(string key1, string key2, char value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06007FA2 RID: 32674 RVA: 0x002CFA60 File Offset: 0x002CDC60
		public EventRecord AddField(string key1, string key2, long value)
		{
			this.Data.Add(new EventRecordField(key1, key2)
			{
				Number = new long?(value)
			});
			return this;
		}

		// Token: 0x06007FA3 RID: 32675 RVA: 0x002CFA90 File Offset: 0x002CDC90
		public EventRecord AddField(string key1, string key2, double value)
		{
			this.Data.Add(new EventRecordField(key1, key2)
			{
				Float = new double?(value)
			});
			return this;
		}

		// Token: 0x06007FA4 RID: 32676 RVA: 0x002CFAC0 File Offset: 0x002CDCC0
		public EventRecord AddField(string key1, string key2, string value)
		{
			this.Data.Add(new EventRecordField(key1, key2)
			{
				String = value
			});
			return this;
		}

		// Token: 0x06007FA5 RID: 32677 RVA: 0x002CFAEC File Offset: 0x002CDCEC
		public EventRecord AddField(string key1, string key2, bool value)
		{
			this.Data.Add(new EventRecordField(key1, key2)
			{
				String = (value ? "true" : "false")
			});
			return this;
		}

		// Token: 0x06007FA6 RID: 32678 RVA: 0x002CFB28 File Offset: 0x002CDD28
		public EventRecord AddField(string key1, string key2, DateTime value)
		{
			this.Data.Add(new EventRecordField(key1, key2)
			{
				DateTime = value
			});
			return this;
		}

		// Token: 0x06007FA7 RID: 32679 RVA: 0x002CFB54 File Offset: 0x002CDD54
		public EventRecord AddField(string key1, string key2, TimeSpan value)
		{
			this.Data.Add(new EventRecordField(key1, key2)
			{
				Number = new long?(value.Ticks * EventRecord.NSPerTick)
			});
			return this;
		}

		// Token: 0x06007FA8 RID: 32680 RVA: 0x002CFB90 File Offset: 0x002CDD90
		public EventRecord AddField(string key1, string key2, Guid value)
		{
			this.Data.Add(new EventRecordField(key1, key2)
			{
				Guid = new Guid?(value)
			});
			return this;
		}

		// Token: 0x06007FA9 RID: 32681 RVA: 0x002CFBC0 File Offset: 0x002CDDC0
		public EventRecord AddField(string key1, string key2, Vector3 vector)
		{
			this.Data.Add(new EventRecordField(key1, key2)
			{
				Vector = new Vector3?(vector)
			});
			return this;
		}

		// Token: 0x06007FAA RID: 32682 RVA: 0x002CFBF0 File Offset: 0x002CDDF0
		public EventRecord AddField(string key, byte[] bytes)
		{
			return this.AddField(key, null, bytes);
		}

		// Token: 0x06007FAB RID: 32683 RVA: 0x002CFBFC File Offset: 0x002CDDFC
		public EventRecord AddField(string key, MemoryStream bytes)
		{
			return this.AddField(key, null, bytes);
		}

		// Token: 0x040079BE RID: 31166
		public static readonly long NSPerTick = 100L;

		// Token: 0x040079BF RID: 31167
		public DateTime Timestamp;

		// Token: 0x040079C0 RID: 31168
		[NonSerialized]
		public bool IsServer;

		// Token: 0x040079C2 RID: 31170
		public List<EventRecordField> Data = new List<EventRecordField>();

		// Token: 0x040079C3 RID: 31171
		public int TimesCreated;

		// Token: 0x040079C4 RID: 31172
		public int TimesSubmitted;

		// Token: 0x040079C5 RID: 31173
		public static readonly Guid SessionId = Guid.NewGuid();
	}
}
