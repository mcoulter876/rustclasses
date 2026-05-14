using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C9D RID: 3229
[CreateAssetMenu(menuName = "Rust/MissionManifest")]
public class MissionManifest : ScriptableObject
{
	// Token: 0x06005CDD RID: 23773 RVA: 0x0020DC84 File Offset: 0x0020BE84
	public static global::MissionManifest Get()
	{
		global::MissionManifest result;
		using (TimeWarning.New("MissionManifest.Get", 0))
		{
			if (global::MissionManifest.instance != null)
			{
				result = global::MissionManifest.instance;
			}
			else
			{
				using (TimeWarning.New("MissionManifest.Get.ResourcesLoadManifest", 0))
				{
					global::MissionManifest.instance = Resources.Load<global::MissionManifest>("MissionManifest");
				}
				using (TimeWarning.New("MissionManifest.Get.PositionGeneratorLoop", 0))
				{
					foreach (global::WorldPositionGenerator worldPositionGenerator in global::MissionManifest.instance.positionGenerators)
					{
						if (!(worldPositionGenerator == null))
						{
							worldPositionGenerator.PrecalculatePositions();
						}
					}
				}
				result = global::MissionManifest.instance;
			}
		}
		return result;
	}

	// Token: 0x06005CDE RID: 23774 RVA: 0x0020DD64 File Offset: 0x0020BF64
	public static global::BaseMission GetFromShortName(string shortname)
	{
		global::BaseMission result;
		using (TimeWarning.New("MissionManifest.GetFromShortName", 0))
		{
			global::MissionManifest missionManifest = global::MissionManifest.Get();
			global::BaseMission baseMission;
			if (missionManifest.missionList == null)
			{
				result = null;
			}
			else if (global::MissionManifest.shortnameToMissionCache.TryGetValue(shortname, out baseMission))
			{
				result = baseMission;
			}
			else
			{
				foreach (global::ScriptableObjectRef scriptableObjectRef in missionManifest.missionList)
				{
					global::BaseMission baseMission2 = scriptableObjectRef.Get() as global::BaseMission;
					if (baseMission2 == null)
					{
						Debug.LogError("Mission manifest is holding reference to a " + scriptableObjectRef.Get().GetType().Name + " with guid " + scriptableObjectRef.guid);
					}
					else if (baseMission2.shortname == shortname)
					{
						global::MissionManifest.shortnameToMissionCache[shortname] = baseMission2;
						return baseMission2;
					}
				}
				result = null;
			}
		}
		return result;
	}

	// Token: 0x06005CDF RID: 23775 RVA: 0x0020DE4C File Offset: 0x0020C04C
	public static global::BaseMission GetFromID(uint id)
	{
		global::BaseMission result;
		using (TimeWarning.New("MissionManifest.GetFromID", 0))
		{
			global::MissionManifest missionManifest = global::MissionManifest.Get();
			global::BaseMission baseMission;
			if (missionManifest.missionList == null)
			{
				result = null;
			}
			else if (global::MissionManifest.idToMissionCache.TryGetValue(id, out baseMission))
			{
				result = baseMission;
			}
			else
			{
				foreach (global::ScriptableObjectRef scriptableObjectRef in missionManifest.missionList)
				{
					global::BaseMission baseMission2 = scriptableObjectRef.Get() as global::BaseMission;
					if (baseMission2 == null)
					{
						Debug.LogError("Mission manifest is holding reference to a " + scriptableObjectRef.Get().GetType().Name + " with guid " + scriptableObjectRef.guid);
					}
					else if (baseMission2.id == id)
					{
						global::MissionManifest.idToMissionCache[id] = baseMission2;
						return baseMission2;
					}
				}
				result = null;
			}
		}
		return result;
	}

	// Token: 0x06005CE0 RID: 23776 RVA: 0x0020DF30 File Offset: 0x0020C130
	public static bool TryGetFromID(uint id, out global::BaseMission mission)
	{
		mission = global::MissionManifest.GetFromID(id);
		return mission != null;
	}

	// Token: 0x04004B8E RID: 19342
	public global::ScriptableObjectRef[] missionList;

	// Token: 0x04004B8F RID: 19343
	public global::WorldPositionGenerator[] positionGenerators;

	// Token: 0x04004B90 RID: 19344
	public static global::MissionManifest instance;

	// Token: 0x04004B91 RID: 19345
	private static Dictionary<uint, global::BaseMission> idToMissionCache = new Dictionary<uint, global::BaseMission>();

	// Token: 0x04004B92 RID: 19346
	private static Dictionary<string, global::BaseMission> shortnameToMissionCache = new Dictionary<string, global::BaseMission>();
}
