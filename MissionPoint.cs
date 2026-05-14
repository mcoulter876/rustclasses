using System;
using System.Collections.Generic;
using Rust;
using UnityEngine;

// Token: 0x02000C9E RID: 3230
public class MissionPoint : MonoBehaviour
{
	// Token: 0x06005CE3 RID: 23779 RVA: 0x0020DF64 File Offset: 0x0020C164
	public static int TypeToIndex(int id)
	{
		return global::MissionPoint.type2index[id];
	}

	// Token: 0x06005CE4 RID: 23780 RVA: 0x0020DF74 File Offset: 0x0020C174
	public static int IndexToType(int idx)
	{
		return 1 << idx;
	}

	// Token: 0x06005CE5 RID: 23781 RVA: 0x0020DF7C File Offset: 0x0020C17C
	public void OnEnable()
	{
		global::MissionPoint.server_allMissionPoints.TryAdd(this);
	}

	// Token: 0x06005CE6 RID: 23782 RVA: 0x0020DF8C File Offset: 0x0020C18C
	private void Start()
	{
		if (this.dropToGround)
		{
			SingletonComponent<InvokeHandler>.Instance.Invoke(new Action(this.DropToGround), 0.5f);
		}
	}

	// Token: 0x06005CE7 RID: 23783 RVA: 0x0020DFB4 File Offset: 0x0020C1B4
	private void DropToGround()
	{
		if (!this)
		{
			return;
		}
		if (Rust.Application.isLoading)
		{
			SingletonComponent<InvokeHandler>.Instance.Invoke(new Action(this.DropToGround), 0.5f);
			return;
		}
		base.transform.DropToGround(false, 100f);
	}

	// Token: 0x06005CE8 RID: 23784 RVA: 0x0020DFF4 File Offset: 0x0020C1F4
	public void OnDisable()
	{
		global::MissionPoint.server_allMissionPoints.Remove(this);
	}

	// Token: 0x06005CE9 RID: 23785 RVA: 0x0020E004 File Offset: 0x0020C204
	public static bool GetMissionPoints(ref List<Vector3> points, Vector3 near, float minDistanceSqr, float maxDistanceSqr, int flags, int exclusionFlags)
	{
		bool result;
		using (TimeWarning.New("MissionPoint.GetMissionPoints", 0))
		{
			bool flag = false;
			for (int i = 0; i < global::MissionPoint.server_allMissionPoints.Count; i++)
			{
				global::MissionPoint missionPoint = global::MissionPoint.server_allMissionPoints[i];
				global::MissionPoint.MissionPointEnum flags2 = missionPoint.Flags;
				Vector3 position = missionPoint.transform.position;
				if ((flags2 & (global::MissionPoint.MissionPointEnum)flags) == (global::MissionPoint.MissionPointEnum)flags && (exclusionFlags == 0 || (flags2 & (global::MissionPoint.MissionPointEnum)exclusionFlags) == (global::MissionPoint.MissionPointEnum)0))
				{
					float num = Vector3.SqrMagnitude(position - near);
					if (num <= maxDistanceSqr && num > minDistanceSqr)
					{
						if (global::BaseMission.blockedPoints.Count > 0)
						{
							bool flag2 = false;
							foreach (ListHashSet<Vector3> listHashSet in global::BaseMission.blockedPoints.Values)
							{
								for (int j = 0; j < listHashSet.Count; j++)
								{
									if (Vector3.SqrMagnitude(listHashSet[j] - position) < 9f)
									{
										flag2 = true;
										break;
									}
								}
								if (flag2)
								{
									break;
								}
							}
							if (flag2)
							{
								goto IL_FB;
							}
						}
						points.Add(position);
						flag = true;
					}
				}
				IL_FB:;
			}
			result = flag;
		}
		return result;
	}

	// Token: 0x04004B93 RID: 19347
	public bool dropToGround = true;

	// Token: 0x04004B94 RID: 19348
	private const float BLOCK_DISTANCE_THRESHOLD = 3f;

	// Token: 0x04004B95 RID: 19349
	private const float BLOCK_DISTANCE_THRESHOLD_SQUARED = 9f;

	// Token: 0x04004B96 RID: 19350
	public const int EVERYTHING = -1;

	// Token: 0x04004B97 RID: 19351
	public const int NOTHING = 0;

	// Token: 0x04004B98 RID: 19352
	public const int EASY_MONUMENT = 1;

	// Token: 0x04004B99 RID: 19353
	public const int MED_MONUMENT = 2;

	// Token: 0x04004B9A RID: 19354
	public const int HARD_MONUMENT = 4;

	// Token: 0x04004B9B RID: 19355
	public const int ITEM_HIDESPOT = 8;

	// Token: 0x04004B9C RID: 19356
	public const int UNDERWATER = 128;

	// Token: 0x04004B9D RID: 19357
	public const int TUTORIAL_BEAR = 256;

	// Token: 0x04004B9E RID: 19358
	public const int ATMOSPHERE_SENSOR = 512;

	// Token: 0x04004B9F RID: 19359
	public const int SAFE_ZONE_MONUMENT = 1024;

	// Token: 0x04004BA0 RID: 19360
	public const int OILRIG_MONUMENT = 2048;

	// Token: 0x04004BA1 RID: 19361
	public const int OILRIG_CCTVROOM = 4096;

	// Token: 0x04004BA2 RID: 19362
	public const int FLOATINGCITY = 8192;

	// Token: 0x04004BA3 RID: 19363
	public const int EASY_MONUMENT_IDX = 0;

	// Token: 0x04004BA4 RID: 19364
	public const int MED_MONUMENT_IDX = 1;

	// Token: 0x04004BA5 RID: 19365
	public const int HARD_MONUMENT_IDX = 2;

	// Token: 0x04004BA6 RID: 19366
	public const int ITEM_HIDESPOT_IDX = 3;

	// Token: 0x04004BA7 RID: 19367
	public const int FOREST_IDX = 4;

	// Token: 0x04004BA8 RID: 19368
	public const int ROADSIDE_IDX = 5;

	// Token: 0x04004BA9 RID: 19369
	public const int BEACH = 6;

	// Token: 0x04004BAA RID: 19370
	public const int UNDERWATER_IDX = 7;

	// Token: 0x04004BAB RID: 19371
	public const int TUTORIAL_BEAR_IDX = 8;

	// Token: 0x04004BAC RID: 19372
	public const int ATMOSPHERE_SENSOR_IDX = 9;

	// Token: 0x04004BAD RID: 19373
	public const int SAFE_ZONE_MONUMENT_IDX = 10;

	// Token: 0x04004BAE RID: 19374
	public const int OILRIG_MONUMENT_IDX = 11;

	// Token: 0x04004BAF RID: 19375
	public const int OILRIG_CCTVROOM_IDX = 12;

	// Token: 0x04004BB0 RID: 19376
	public const int FLOATINGCITY_IDX = 13;

	// Token: 0x04004BB1 RID: 19377
	private static Dictionary<int, int> type2index = new Dictionary<int, int>
	{
		{
			1,
			0
		},
		{
			2,
			1
		},
		{
			4,
			2
		},
		{
			8,
			3
		},
		{
			128,
			7
		},
		{
			256,
			8
		},
		{
			512,
			9
		},
		{
			1024,
			10
		},
		{
			2048,
			11
		},
		{
			4096,
			12
		},
		{
			8192,
			13
		}
	};

	// Token: 0x04004BB2 RID: 19378
	[InspectorFlags]
	public global::MissionPoint.MissionPointEnum Flags = (global::MissionPoint.MissionPointEnum)(-1);

	// Token: 0x04004BB3 RID: 19379
	public static ListHashSet<global::MissionPoint> server_allMissionPoints = new ListHashSet<global::MissionPoint>();

	// Token: 0x02000C9F RID: 3231
	public enum MissionPointEnum
	{
		// Token: 0x04004BB5 RID: 19381
		EasyMonument = 1,
		// Token: 0x04004BB6 RID: 19382
		MediumMonument,
		// Token: 0x04004BB7 RID: 19383
		HardMonument = 4,
		// Token: 0x04004BB8 RID: 19384
		Item_Hidespot = 8,
		// Token: 0x04004BB9 RID: 19385
		Underwater = 128,
		// Token: 0x04004BBA RID: 19386
		Tutorial_Bear = 256,
		// Token: 0x04004BBB RID: 19387
		AtmosphereSensor = 512,
		// Token: 0x04004BBC RID: 19388
		SafeZoneMonument = 1024,
		// Token: 0x04004BBD RID: 19389
		OilRigMonument = 2048,
		// Token: 0x04004BBE RID: 19390
		OilRigCCTVRoom = 4096,
		// Token: 0x04004BBF RID: 19391
		FloatingCity = 8192
	}
}
