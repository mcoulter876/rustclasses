using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000DFC RID: 3580
public class CollateTrainTracks : global::ProceduralComponent
{
	// Token: 0x170007B0 RID: 1968
	// (get) Token: 0x06006328 RID: 25384 RVA: 0x00231C1C File Offset: 0x0022FE1C
	public override bool RunOnCache
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06006329 RID: 25385 RVA: 0x00231C20 File Offset: 0x0022FE20
	public override void Process(uint seed)
	{
		global::TrainTrackSpline[] array = UnityEngine.Object.FindObjectsOfType<global::TrainTrackSpline>();
		for (int i = array.Length - 1; i >= 0; i--)
		{
			global::CollateTrainTracks.<>c__DisplayClass5_0 CS$<>8__locals1;
			CS$<>8__locals1.ourSpline = array[i];
			if (CS$<>8__locals1.ourSpline.dataIndex < 0 && CS$<>8__locals1.ourSpline.points.Length > 3)
			{
				global::CollateTrainTracks.<>c__DisplayClass5_1 CS$<>8__locals2;
				CS$<>8__locals2.nodeIndex = CS$<>8__locals1.ourSpline.points.Length - 2;
				while (CS$<>8__locals2.nodeIndex >= 1)
				{
					global::CollateTrainTracks.<>c__DisplayClass5_2 CS$<>8__locals3;
					CS$<>8__locals3.ourPos = CS$<>8__locals1.ourSpline.points[CS$<>8__locals2.nodeIndex];
					CS$<>8__locals3.ourTangent = CS$<>8__locals1.ourSpline.tangents[CS$<>8__locals2.nodeIndex];
					foreach (global::TrainTrackSpline trainTrackSpline in array)
					{
						if (!(CS$<>8__locals1.ourSpline == trainTrackSpline))
						{
							Vector3 startPointWorld = trainTrackSpline.GetStartPointWorld();
							Vector3 endPointWorld = trainTrackSpline.GetEndPointWorld();
							Vector3 startTangentWorld = trainTrackSpline.GetStartTangentWorld();
							Vector3 endTangentWorld = trainTrackSpline.GetEndTangentWorld();
							if (!global::CollateTrainTracks.<Process>g__CompareNodes|5_1(startPointWorld, startTangentWorld, ref CS$<>8__locals1, ref CS$<>8__locals2, ref CS$<>8__locals3) && !global::CollateTrainTracks.<Process>g__CompareNodes|5_1(endPointWorld, endTangentWorld, ref CS$<>8__locals1, ref CS$<>8__locals2, ref CS$<>8__locals3) && !global::CollateTrainTracks.<Process>g__CompareNodes|5_1(startPointWorld, -startTangentWorld, ref CS$<>8__locals1, ref CS$<>8__locals2, ref CS$<>8__locals3))
							{
								global::CollateTrainTracks.<Process>g__CompareNodes|5_1(endPointWorld, -endTangentWorld, ref CS$<>8__locals1, ref CS$<>8__locals2, ref CS$<>8__locals3);
							}
						}
					}
					int j = CS$<>8__locals2.nodeIndex;
					CS$<>8__locals2.nodeIndex = j - 1;
				}
			}
		}
		array = UnityEngine.Object.FindObjectsOfType<global::TrainTrackSpline>();
		global::TrainTrackSpline[] array2 = array;
		for (int j = 0; j < array2.Length; j++)
		{
			global::CollateTrainTracks.<>c__DisplayClass5_3 CS$<>8__locals4;
			CS$<>8__locals4.ourSpline = array2[j];
			global::CollateTrainTracks.<>c__DisplayClass5_4 CS$<>8__locals5;
			CS$<>8__locals5.ourStartPos = CS$<>8__locals4.ourSpline.GetStartPointWorld();
			CS$<>8__locals5.ourEndPos = CS$<>8__locals4.ourSpline.GetEndPointWorld();
			CS$<>8__locals5.ourStartTangent = CS$<>8__locals4.ourSpline.GetStartTangentWorld();
			CS$<>8__locals5.ourEndTangent = CS$<>8__locals4.ourSpline.GetEndTangentWorld();
			if (global::CollateTrainTracks.<Process>g__NodesConnect|5_0(CS$<>8__locals5.ourStartPos, CS$<>8__locals5.ourEndPos, CS$<>8__locals5.ourStartTangent, CS$<>8__locals5.ourEndTangent))
			{
				CS$<>8__locals4.ourSpline.AddTrackConnection(CS$<>8__locals4.ourSpline, global::TrainTrackSpline.TrackPosition.Next, global::TrainTrackSpline.TrackOrientation.Same);
				CS$<>8__locals4.ourSpline.AddTrackConnection(CS$<>8__locals4.ourSpline, global::TrainTrackSpline.TrackPosition.Prev, global::TrainTrackSpline.TrackOrientation.Same);
			}
			else
			{
				global::TrainTrackSpline[] array3 = array;
				for (int k = 0; k < array3.Length; k++)
				{
					global::CollateTrainTracks.<>c__DisplayClass5_5 CS$<>8__locals6;
					CS$<>8__locals6.otherSpline = array3[k];
					if (!(CS$<>8__locals4.ourSpline == CS$<>8__locals6.otherSpline))
					{
						global::CollateTrainTracks.<>c__DisplayClass5_6 CS$<>8__locals7;
						CS$<>8__locals7.theirStartPos = CS$<>8__locals6.otherSpline.GetStartPointWorld();
						CS$<>8__locals7.theirEndPos = CS$<>8__locals6.otherSpline.GetEndPointWorld();
						CS$<>8__locals7.theirStartTangent = CS$<>8__locals6.otherSpline.GetStartTangentWorld();
						CS$<>8__locals7.theirEndTangent = CS$<>8__locals6.otherSpline.GetEndTangentWorld();
						if (!global::CollateTrainTracks.<Process>g__CompareNodes|5_2(false, true, ref CS$<>8__locals4, ref CS$<>8__locals5, ref CS$<>8__locals6, ref CS$<>8__locals7) && !global::CollateTrainTracks.<Process>g__CompareNodes|5_2(false, false, ref CS$<>8__locals4, ref CS$<>8__locals5, ref CS$<>8__locals6, ref CS$<>8__locals7) && !global::CollateTrainTracks.<Process>g__CompareNodes|5_2(true, true, ref CS$<>8__locals4, ref CS$<>8__locals5, ref CS$<>8__locals6, ref CS$<>8__locals7))
						{
							global::CollateTrainTracks.<Process>g__CompareNodes|5_2(true, false, ref CS$<>8__locals4, ref CS$<>8__locals5, ref CS$<>8__locals6, ref CS$<>8__locals7);
						}
					}
				}
			}
		}
	}

	// Token: 0x0600632B RID: 25387 RVA: 0x00231F34 File Offset: 0x00230134
	[CompilerGenerated]
	internal static bool <Process>g__CompareNodes|5_1(Vector3 theirPos, Vector3 theirTangent, ref global::CollateTrainTracks.<>c__DisplayClass5_0 A_2, ref global::CollateTrainTracks.<>c__DisplayClass5_1 A_3, ref global::CollateTrainTracks.<>c__DisplayClass5_2 A_4)
	{
		if (global::CollateTrainTracks.<Process>g__NodesConnect|5_0(A_4.ourPos, theirPos, A_4.ourTangent, theirTangent))
		{
			global::TrainTrackSpline trainTrackSpline = A_2.ourSpline.gameObject.AddComponent<global::TrainTrackSpline>();
			Vector3[] array = new Vector3[A_2.ourSpline.points.Length - A_3.nodeIndex];
			Vector3[] array2 = new Vector3[A_2.ourSpline.points.Length - A_3.nodeIndex];
			Vector3[] array3 = new Vector3[A_3.nodeIndex + 1];
			Vector3[] array4 = new Vector3[A_3.nodeIndex + 1];
			for (int i = A_2.ourSpline.points.Length - 1; i >= 0; i--)
			{
				if (i >= A_3.nodeIndex)
				{
					array[i - A_3.nodeIndex] = A_2.ourSpline.points[i];
					array2[i - A_3.nodeIndex] = A_2.ourSpline.tangents[i];
				}
				if (i <= A_3.nodeIndex)
				{
					array3[i] = A_2.ourSpline.points[i];
					array4[i] = A_2.ourSpline.tangents[i];
				}
			}
			A_2.ourSpline.SetAll(array3, array4, A_2.ourSpline);
			trainTrackSpline.SetAll(array, array2, A_2.ourSpline);
			int nodeIndex = A_3.nodeIndex;
			A_3.nodeIndex = nodeIndex - 1;
			return true;
		}
		return false;
	}

	// Token: 0x0600632C RID: 25388 RVA: 0x002320A4 File Offset: 0x002302A4
	[CompilerGenerated]
	internal static bool <Process>g__CompareNodes|5_2(bool ourStart, bool theirStart, ref global::CollateTrainTracks.<>c__DisplayClass5_3 A_2, ref global::CollateTrainTracks.<>c__DisplayClass5_4 A_3, ref global::CollateTrainTracks.<>c__DisplayClass5_5 A_4, ref global::CollateTrainTracks.<>c__DisplayClass5_6 A_5)
	{
		Vector3 ourPos = ourStart ? A_3.ourStartPos : A_3.ourEndPos;
		Vector3 ourTangent = ourStart ? A_3.ourStartTangent : A_3.ourEndTangent;
		Vector3 theirPos = theirStart ? A_5.theirStartPos : A_5.theirEndPos;
		Vector3 vector = theirStart ? A_5.theirStartTangent : A_5.theirEndTangent;
		if (ourStart == theirStart)
		{
			vector *= -1f;
		}
		if (global::CollateTrainTracks.<Process>g__NodesConnect|5_0(ourPos, theirPos, ourTangent, vector))
		{
			if (ourStart)
			{
				A_2.ourSpline.AddTrackConnection(A_4.otherSpline, global::TrainTrackSpline.TrackPosition.Prev, theirStart ? global::TrainTrackSpline.TrackOrientation.Reverse : global::TrainTrackSpline.TrackOrientation.Same);
			}
			else
			{
				A_2.ourSpline.AddTrackConnection(A_4.otherSpline, global::TrainTrackSpline.TrackPosition.Next, theirStart ? global::TrainTrackSpline.TrackOrientation.Same : global::TrainTrackSpline.TrackOrientation.Reverse);
			}
			if (theirStart)
			{
				A_4.otherSpline.AddTrackConnection(A_2.ourSpline, global::TrainTrackSpline.TrackPosition.Prev, ourStart ? global::TrainTrackSpline.TrackOrientation.Reverse : global::TrainTrackSpline.TrackOrientation.Same);
			}
			else
			{
				A_4.otherSpline.AddTrackConnection(A_2.ourSpline, global::TrainTrackSpline.TrackPosition.Next, ourStart ? global::TrainTrackSpline.TrackOrientation.Same : global::TrainTrackSpline.TrackOrientation.Reverse);
			}
			return true;
		}
		return false;
	}

	// Token: 0x0600632D RID: 25389 RVA: 0x0023218C File Offset: 0x0023038C
	[CompilerGenerated]
	internal static bool <Process>g__NodesConnect|5_0(Vector3 ourPos, Vector3 theirPos, Vector3 ourTangent, Vector3 theirTangent)
	{
		return Vector3.SqrMagnitude(ourPos - theirPos) < 0.010000001f && Vector3.Angle(ourTangent, theirTangent) < 10f;
	}

	// Token: 0x0400517F RID: 20863
	private const float MAX_NODE_DIST = 0.1f;

	// Token: 0x04005180 RID: 20864
	private const float MAX_NODE_DIST_SQR = 0.010000001f;

	// Token: 0x04005181 RID: 20865
	private const float MAX_NODE_ANGLE = 10f;
}
