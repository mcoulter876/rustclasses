using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020009ED RID: 2541
public class TrainTrackSpline : global::WorldSpline
{
	// Token: 0x17000642 RID: 1602
	// (get) Token: 0x06005181 RID: 20865 RVA: 0x001D4F8C File Offset: 0x001D318C
	public bool HasNextTrack
	{
		get
		{
			return this.nextTracks.Count > 0;
		}
	}

	// Token: 0x17000643 RID: 1603
	// (get) Token: 0x06005182 RID: 20866 RVA: 0x001D4F9C File Offset: 0x001D319C
	public bool HasPrevTrack
	{
		get
		{
			return this.prevTracks.Count > 0;
		}
	}

	// Token: 0x06005183 RID: 20867 RVA: 0x001D4FAC File Offset: 0x001D31AC
	public void SetAll(Vector3[] points, Vector3[] tangents, global::TrainTrackSpline sourceSpline)
	{
		this.points = points;
		this.tangents = tangents;
		this.lutInterval = sourceSpline.lutInterval;
		this.isStation = sourceSpline.isStation;
		this.aboveGroundSpawn = sourceSpline.aboveGroundSpawn;
		this.hierarchy = sourceSpline.hierarchy;
	}

	// Token: 0x06005184 RID: 20868 RVA: 0x001D4FEC File Offset: 0x001D31EC
	public global::TrainTrackSpline.MoveResult MoveAlongSpline(float prevSplineDist, Vector3 askerForward, float distMoved, global::TrainTrackSpline.TrackRequest tReq = default(global::TrainTrackSpline.TrackRequest), global::TrainTrackSpline.MoveRequest.SplineAction onSpline = null)
	{
		global::TrainTrackSpline.MoveRequest request = new global::TrainTrackSpline.MoveRequest(prevSplineDist, distMoved, onSpline, tReq);
		bool facingForward = this.IsForward(askerForward, prevSplineDist);
		return this.MoveAlongSpline(request, facingForward, 0f);
	}

	// Token: 0x06005185 RID: 20869 RVA: 0x001D501C File Offset: 0x001D321C
	private global::TrainTrackSpline.MoveResult MoveAlongSpline(global::TrainTrackSpline.MoveRequest request, bool facingForward, float prevDistMoved)
	{
		global::TrainTrackSpline.MoveResult moveResult = new global::TrainTrackSpline.MoveResult
		{
			totalDistMoved = prevDistMoved
		};
		global::WorldSplineData data = base.GetData();
		moveResult.distAlongSpline = request.ProjectEndDist(facingForward);
		if (request.onSpline != null)
		{
			moveResult = request.onSpline(moveResult, request, this, data.Length);
		}
		moveResult.spline = this;
		if (moveResult.distAlongSpline < 0f)
		{
			moveResult.totalDistMoved += request.distAlongSpline;
			moveResult = this.MoveToPrevSpline(moveResult, request, facingForward);
		}
		else if (moveResult.distAlongSpline > data.Length)
		{
			moveResult.totalDistMoved += data.Length - request.distAlongSpline;
			moveResult = this.MoveToNextSpline(moveResult, request, facingForward, data.Length);
		}
		else
		{
			moveResult.totalDistMoved += Mathf.Abs(moveResult.distAlongSpline - request.distAlongSpline);
		}
		return moveResult;
	}

	// Token: 0x06005186 RID: 20870 RVA: 0x001D50F8 File Offset: 0x001D32F8
	private global::TrainTrackSpline.MoveResult MoveToNextSpline(global::TrainTrackSpline.MoveResult result, global::TrainTrackSpline.MoveRequest request, bool facingForward, float splineLength)
	{
		if (this.HasNextTrack)
		{
			global::TrainTrackSpline.ConnectedTrackInfo trackSelection = this.GetTrackSelection(this.nextTracks, this.straightestNextIndex, true, facingForward, request.trackRequest);
			request.maxMoveDist = (facingForward ? (result.distAlongSpline - splineLength) : (-(result.distAlongSpline - splineLength)));
			if (trackSelection.orientation == global::TrainTrackSpline.TrackOrientation.Same)
			{
				request.distAlongSpline = 0f;
			}
			else
			{
				request.distAlongSpline = trackSelection.track.GetLength();
				facingForward = !facingForward;
			}
			return trackSelection.track.MoveAlongSpline(request, facingForward, result.totalDistMoved);
		}
		result.atEndOfLine = true;
		result.distAlongSpline = splineLength;
		return result;
	}

	// Token: 0x06005187 RID: 20871 RVA: 0x001D519C File Offset: 0x001D339C
	private global::TrainTrackSpline.MoveResult MoveToPrevSpline(global::TrainTrackSpline.MoveResult result, global::TrainTrackSpline.MoveRequest request, bool facingForward)
	{
		if (this.HasPrevTrack)
		{
			global::TrainTrackSpline.ConnectedTrackInfo trackSelection = this.GetTrackSelection(this.prevTracks, this.straightestPrevIndex, false, facingForward, request.trackRequest);
			request.maxMoveDist = (facingForward ? result.distAlongSpline : (-result.distAlongSpline));
			if (trackSelection.orientation == global::TrainTrackSpline.TrackOrientation.Same)
			{
				request.distAlongSpline = trackSelection.track.GetLength();
			}
			else
			{
				request.distAlongSpline = 0f;
				facingForward = !facingForward;
			}
			return trackSelection.track.MoveAlongSpline(request, facingForward, result.totalDistMoved);
		}
		result.atEndOfLine = true;
		result.distAlongSpline = 0f;
		return result;
	}

	// Token: 0x06005188 RID: 20872 RVA: 0x001D523C File Offset: 0x001D343C
	public float GetDistance(Vector3 position, float maxError, out float minSplineDist)
	{
		global::WorldSplineData data = base.GetData();
		float num = maxError * maxError;
		Vector3 b = base.transform.InverseTransformPoint(position);
		float num2 = float.MaxValue;
		minSplineDist = 0f;
		int num3 = 0;
		int num4 = data.LUTValues.Count;
		if (data.Length > 40f)
		{
			int num5 = 0;
			while ((float)num5 < data.Length + 10f)
			{
				float num6 = Vector3.SqrMagnitude(data.GetPointCubicHermite((float)num5) - b);
				if (num6 < num2)
				{
					num2 = num6;
					minSplineDist = (float)num5;
				}
				num5 += 10;
			}
			num3 = Mathf.FloorToInt(Mathf.Max(0f, minSplineDist - 10f + 1f));
			num4 = Mathf.CeilToInt(Mathf.Min((float)data.LUTValues.Count, minSplineDist + 10f - 1f));
		}
		for (int i = num3; i < num4; i++)
		{
			global::WorldSplineData.LUTEntry lutentry = data.LUTValues[i];
			for (int j = 0; j < lutentry.points.Count; j++)
			{
				global::WorldSplineData.LUTEntry.LUTPoint lutpoint = lutentry.points[j];
				float num7 = Vector3.SqrMagnitude(lutpoint.pos - b);
				if (num7 < num2)
				{
					num2 = num7;
					minSplineDist = lutpoint.distance;
					if (num7 < num)
					{
						break;
					}
				}
			}
		}
		return Mathf.Sqrt(num2);
	}

	// Token: 0x06005189 RID: 20873 RVA: 0x001D5390 File Offset: 0x001D3590
	public float GetLength()
	{
		return base.GetData().Length;
	}

	// Token: 0x0600518A RID: 20874 RVA: 0x001D53A0 File Offset: 0x001D35A0
	public Vector3 GetPosition(float distance)
	{
		return base.GetPointCubicHermiteWorld(distance);
	}

	// Token: 0x0600518B RID: 20875 RVA: 0x001D53AC File Offset: 0x001D35AC
	public Vector3 GetPositionAndTangent(float distance, Vector3 askerForward, out Vector3 tangent)
	{
		Vector3 pointAndTangentCubicHermiteWorld = base.GetPointAndTangentCubicHermiteWorld(distance, out tangent);
		if (Vector3.Dot(askerForward, tangent) < 0f)
		{
			tangent = -tangent;
		}
		return pointAndTangentCubicHermiteWorld;
	}

	// Token: 0x0600518C RID: 20876 RVA: 0x001D53DC File Offset: 0x001D35DC
	public void AddTrackConnection(global::TrainTrackSpline track, global::TrainTrackSpline.TrackPosition p, global::TrainTrackSpline.TrackOrientation o)
	{
		List<global::TrainTrackSpline.ConnectedTrackInfo> list = (p == global::TrainTrackSpline.TrackPosition.Next) ? this.nextTracks : this.prevTracks;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].track == track)
			{
				return;
			}
		}
		Vector3 position = (p == global::TrainTrackSpline.TrackPosition.Next) ? this.points[this.points.Length - 2] : this.points[0];
		Vector3 position2 = (p == global::TrainTrackSpline.TrackPosition.Next) ? this.points[this.points.Length - 1] : this.points[1];
		Vector3 from = base.transform.TransformPoint(position2) - base.transform.TransformPoint(position);
		Vector3 initialVector = global::TrainTrackSpline.GetInitialVector(track, p, o);
		float num = Vector3.SignedAngle(from, initialVector, Vector3.up);
		int num2 = 0;
		while (num2 < list.Count && list[num2].angle <= num)
		{
			num2++;
		}
		list.Insert(num2, new global::TrainTrackSpline.ConnectedTrackInfo(track, o, num));
		int num3 = int.MaxValue;
		for (int j = 0; j < list.Count; j++)
		{
			num3 = Mathf.Min(num3, list[j].track.hierarchy);
		}
		float num4 = float.MaxValue;
		int num5 = 0;
		for (int k = 0; k < list.Count; k++)
		{
			global::TrainTrackSpline.ConnectedTrackInfo connectedTrackInfo = list[k];
			if (connectedTrackInfo.track.hierarchy <= num3)
			{
				float num6 = Mathf.Abs(connectedTrackInfo.angle);
				if (num6 < num4)
				{
					num4 = num6;
					num5 = k;
					if (num4 == 0f)
					{
						break;
					}
				}
			}
		}
		if (p == global::TrainTrackSpline.TrackPosition.Next)
		{
			this.straightestNextIndex = num5;
			return;
		}
		this.straightestPrevIndex = num5;
	}

	// Token: 0x0600518D RID: 20877 RVA: 0x001D5584 File Offset: 0x001D3784
	public void RegisterTrackUser(global::TrainTrackSpline.ITrainTrackUser user)
	{
		this.trackUsers.Add(user);
	}

	// Token: 0x0600518E RID: 20878 RVA: 0x001D5594 File Offset: 0x001D3794
	public void DeregisterTrackUser(global::TrainTrackSpline.ITrainTrackUser user)
	{
		if (user == null)
		{
			return;
		}
		this.trackUsers.Remove(user);
	}

	// Token: 0x0600518F RID: 20879 RVA: 0x001D55A8 File Offset: 0x001D37A8
	public void RegisterSignal(global::TrainSignal signal)
	{
		this.signals.Add(signal);
	}

	// Token: 0x06005190 RID: 20880 RVA: 0x001D55B8 File Offset: 0x001D37B8
	public void DeregisterSignal(global::TrainSignal signal)
	{
		if (signal == null)
		{
			return;
		}
		this.signals.Remove(signal);
	}

	// Token: 0x06005191 RID: 20881 RVA: 0x001D55D4 File Offset: 0x001D37D4
	public bool IsForward(Vector3 askerForward, float askerSplineDist)
	{
		global::WorldSplineData data = base.GetData();
		Vector3 tangentCubicHermiteWorld = base.GetTangentCubicHermiteWorld(askerSplineDist, data);
		return Vector3.Dot(askerForward, tangentCubicHermiteWorld) >= 0f;
	}

	// Token: 0x06005192 RID: 20882 RVA: 0x001D5604 File Offset: 0x001D3804
	public bool HasValidHazardWithin(global::TrainCar asker, float askerSplineDist, float minHazardDist, float maxHazardDist, global::TrainTrackSpline.TrackSelection trackSelection, float trackSpeed, global::TrainTrackSpline preferredAltA, global::TrainTrackSpline preferredAltB)
	{
		Vector3 askerForward = (trackSpeed >= 0f) ? asker.transform.forward : (-asker.transform.forward);
		bool movingForward = this.IsForward(askerForward, askerSplineDist);
		return this.HasValidHazardWithin(asker, askerForward, askerSplineDist, minHazardDist, maxHazardDist, trackSelection, movingForward, preferredAltA, preferredAltB);
	}

	// Token: 0x06005193 RID: 20883 RVA: 0x001D5654 File Offset: 0x001D3854
	public bool HasValidHazardWithin(global::TrainTrackSpline.ITrainTrackUser asker, Vector3 askerForward, float askerSplineDist, float minHazardDist, float maxHazardDist, global::TrainTrackSpline.TrackSelection trackSelection, bool movingForward, global::TrainTrackSpline preferredAltA, global::TrainTrackSpline preferredAltB)
	{
		global::WorldSplineData data = base.GetData();
		foreach (global::TrainTrackSpline.ITrainTrackUser trainTrackUser in this.trackUsers)
		{
			if (trainTrackUser != asker)
			{
				Vector3 rhs = trainTrackUser.Position - asker.Position;
				if (Vector3.Dot(askerForward, rhs) >= 0f)
				{
					float magnitude = rhs.magnitude;
					if (magnitude > minHazardDist && magnitude < maxHazardDist)
					{
						Vector3 worldVelocity = trainTrackUser.GetWorldVelocity();
						if (worldVelocity.sqrMagnitude < 4f || Vector3.Dot(worldVelocity, rhs) < 0f)
						{
							return true;
						}
					}
				}
			}
		}
		float num = movingForward ? (askerSplineDist + minHazardDist) : (askerSplineDist - minHazardDist);
		float num2 = movingForward ? (askerSplineDist + maxHazardDist) : (askerSplineDist - maxHazardDist);
		if (num2 < 0f)
		{
			if (this.HasPrevTrack)
			{
				global::TrainTrackSpline.TrackRequest request = new global::TrainTrackSpline.TrackRequest(trackSelection, preferredAltA, preferredAltB);
				global::TrainTrackSpline.ConnectedTrackInfo trackSelection2 = this.GetTrackSelection(this.prevTracks, this.straightestPrevIndex, false, movingForward, request);
				if (trackSelection2.orientation == global::TrainTrackSpline.TrackOrientation.Same)
				{
					askerSplineDist = trackSelection2.track.GetLength();
				}
				else
				{
					askerSplineDist = 0f;
					movingForward = !movingForward;
				}
				float minHazardDist2 = Mathf.Max(-num, 0f);
				float maxHazardDist2 = -num2;
				return trackSelection2.track.HasValidHazardWithin(asker, askerForward, askerSplineDist, minHazardDist2, maxHazardDist2, trackSelection, movingForward, preferredAltA, preferredAltB);
			}
		}
		else if (num2 > data.Length && this.HasNextTrack)
		{
			global::TrainTrackSpline.TrackRequest request2 = new global::TrainTrackSpline.TrackRequest(trackSelection, preferredAltA, preferredAltB);
			global::TrainTrackSpline.ConnectedTrackInfo trackSelection3 = this.GetTrackSelection(this.nextTracks, this.straightestNextIndex, true, movingForward, request2);
			if (trackSelection3.orientation == global::TrainTrackSpline.TrackOrientation.Same)
			{
				askerSplineDist = 0f;
			}
			else
			{
				askerSplineDist = trackSelection3.track.GetLength();
				movingForward = !movingForward;
			}
			float minHazardDist3 = Mathf.Max(num - data.Length, 0f);
			float maxHazardDist3 = num2 - data.Length;
			return trackSelection3.track.HasValidHazardWithin(asker, askerForward, askerSplineDist, minHazardDist3, maxHazardDist3, trackSelection, movingForward, preferredAltA, preferredAltB);
		}
		return false;
	}

	// Token: 0x06005194 RID: 20884 RVA: 0x001D5870 File Offset: 0x001D3A70
	public bool HasAnyUsers()
	{
		return this.trackUsers.Count > 0;
	}

	// Token: 0x06005195 RID: 20885 RVA: 0x001D5880 File Offset: 0x001D3A80
	public bool HasAnyUsersOfType(global::TrainCar.TrainCarType carType)
	{
		using (HashSet<global::TrainTrackSpline.ITrainTrackUser>.Enumerator enumerator = this.trackUsers.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.CarType == carType)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06005196 RID: 20886 RVA: 0x001D58DC File Offset: 0x001D3ADC
	public bool HasConnectedTrack(global::TrainTrackSpline tts)
	{
		return this.HasConnectedNextTrack(tts) || this.HasConnectedPrevTrack(tts);
	}

	// Token: 0x06005197 RID: 20887 RVA: 0x001D58F0 File Offset: 0x001D3AF0
	public bool HasConnectedNextTrack(global::TrainTrackSpline tts)
	{
		using (List<global::TrainTrackSpline.ConnectedTrackInfo>.Enumerator enumerator = this.nextTracks.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.track == tts)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06005198 RID: 20888 RVA: 0x001D5950 File Offset: 0x001D3B50
	public bool HasConnectedPrevTrack(global::TrainTrackSpline tts)
	{
		using (List<global::TrainTrackSpline.ConnectedTrackInfo>.Enumerator enumerator = this.prevTracks.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.track == tts)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06005199 RID: 20889 RVA: 0x001D59B0 File Offset: 0x001D3BB0
	public static Vector3 GetInitialVector(global::TrainTrackSpline track, global::TrainTrackSpline.TrackPosition p, global::TrainTrackSpline.TrackOrientation o)
	{
		Vector3 position;
		Vector3 position2;
		if (p == global::TrainTrackSpline.TrackPosition.Next)
		{
			if (o == global::TrainTrackSpline.TrackOrientation.Reverse)
			{
				position = track.points[track.points.Length - 1];
				position2 = track.points[track.points.Length - 2];
			}
			else
			{
				position = track.points[0];
				position2 = track.points[1];
			}
		}
		else if (o == global::TrainTrackSpline.TrackOrientation.Reverse)
		{
			position = track.points[1];
			position2 = track.points[0];
		}
		else
		{
			position = track.points[track.points.Length - 2];
			position2 = track.points[track.points.Length - 1];
		}
		return track.transform.TransformPoint(position2) - track.transform.TransformPoint(position);
	}

	// Token: 0x0600519A RID: 20890 RVA: 0x001D5A78 File Offset: 0x001D3C78
	protected override void OnDrawGizmosSelected()
	{
		base.OnDrawGizmosSelected();
		for (int i = 0; i < this.nextTracks.Count; i++)
		{
			Color splineColour = Color.white;
			if (this.straightestNextIndex != i && this.nextTracks.Count > 1)
			{
				if (i == 0)
				{
					splineColour = Color.green;
				}
				else if (i == this.nextTracks.Count - 1)
				{
					splineColour = Color.yellow;
				}
			}
			global::WorldSpline.DrawSplineGizmo(this.nextTracks[i].track, splineColour);
		}
		for (int j = 0; j < this.prevTracks.Count; j++)
		{
			Color splineColour2 = Color.white;
			if (this.straightestPrevIndex != j && this.prevTracks.Count > 1)
			{
				if (j == 0)
				{
					splineColour2 = Color.green;
				}
				else if (j == this.nextTracks.Count - 1)
				{
					splineColour2 = Color.yellow;
				}
			}
			global::WorldSpline.DrawSplineGizmo(this.prevTracks[j].track, splineColour2);
		}
	}

	// Token: 0x0600519B RID: 20891 RVA: 0x001D5B64 File Offset: 0x001D3D64
	public global::TrainTrackSpline.ConnectedTrackInfo GetTrackSelection(List<global::TrainTrackSpline.ConnectedTrackInfo> trackOptions, int straightestIndex, bool nextTrack, bool trainForward, global::TrainTrackSpline.TrackRequest request)
	{
		if (trackOptions.Count == 1)
		{
			return trackOptions[0];
		}
		foreach (global::TrainTrackSpline.ConnectedTrackInfo connectedTrackInfo in trackOptions)
		{
			if (connectedTrackInfo.track == request.preferredAltA || connectedTrackInfo.track == request.preferredAltB)
			{
				return connectedTrackInfo;
			}
		}
		bool flag = nextTrack ^ trainForward;
		global::TrainTrackSpline.TrackSelection trackSelection = request.trackSelection;
		if (trackSelection != global::TrainTrackSpline.TrackSelection.Left)
		{
			if (trackSelection != global::TrainTrackSpline.TrackSelection.Right)
			{
				return trackOptions[straightestIndex];
			}
			if (!flag)
			{
				return trackOptions[trackOptions.Count - 1];
			}
			return trackOptions[0];
		}
		else
		{
			if (!flag)
			{
				return trackOptions[0];
			}
			return trackOptions[trackOptions.Count - 1];
		}
		global::TrainTrackSpline.ConnectedTrackInfo result;
		return result;
	}

	// Token: 0x0600519C RID: 20892 RVA: 0x001D5C40 File Offset: 0x001D3E40
	public static bool TryFindTrackNear(Vector3 pos, float maxDist, out global::TrainTrackSpline splineResult, out float distResult)
	{
		splineResult = null;
		distResult = 0f;
		List<Collider> list = Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapSphere(pos, maxDist, list, 65536, QueryTriggerInteraction.Ignore);
		if (list.Count > 0)
		{
			List<global::TrainTrackSpline> list2 = Pool.Get<List<global::TrainTrackSpline>>();
			float num = float.MaxValue;
			foreach (Collider collider in list)
			{
				collider.GetComponentsInParent<global::TrainTrackSpline>(false, list2);
				if (list2.Count > 0)
				{
					foreach (global::TrainTrackSpline trainTrackSpline in list2)
					{
						float num2;
						float distance = trainTrackSpline.GetDistance(pos, 1f, out num2);
						if (distance < num)
						{
							num = distance;
							distResult = num2;
							splineResult = trainTrackSpline;
						}
					}
				}
			}
			Pool.FreeUnmanaged<global::TrainTrackSpline>(ref list2);
		}
		Pool.FreeUnmanaged<Collider>(ref list);
		return splineResult != null;
	}

	// Token: 0x04003FCA RID: 16330
	[Tooltip("Is this track spline part of a train station?")]
	public bool isStation;

	// Token: 0x04003FCB RID: 16331
	[Tooltip("Can above-ground trains spawn here?")]
	public bool aboveGroundSpawn;

	// Token: 0x04003FCC RID: 16332
	public int hierarchy;

	// Token: 0x04003FCD RID: 16333
	public static List<global::TrainTrackSpline> SidingSplines = new List<global::TrainTrackSpline>();

	// Token: 0x04003FCE RID: 16334
	public readonly List<global::TrainTrackSpline.ConnectedTrackInfo> nextTracks = new List<global::TrainTrackSpline.ConnectedTrackInfo>();

	// Token: 0x04003FCF RID: 16335
	public int straightestNextIndex;

	// Token: 0x04003FD0 RID: 16336
	public readonly List<global::TrainTrackSpline.ConnectedTrackInfo> prevTracks = new List<global::TrainTrackSpline.ConnectedTrackInfo>();

	// Token: 0x04003FD1 RID: 16337
	public int straightestPrevIndex;

	// Token: 0x04003FD2 RID: 16338
	[NonSerialized]
	public HashSet<global::TrainTrackSpline.ITrainTrackUser> trackUsers = new HashSet<global::TrainTrackSpline.ITrainTrackUser>();

	// Token: 0x04003FD3 RID: 16339
	[NonSerialized]
	public HashSet<global::TrainSignal> signals = new HashSet<global::TrainSignal>();

	// Token: 0x020009EE RID: 2542
	public enum TrackSelection
	{
		// Token: 0x04003FD5 RID: 16341
		Default,
		// Token: 0x04003FD6 RID: 16342
		Left,
		// Token: 0x04003FD7 RID: 16343
		Right
	}

	// Token: 0x020009EF RID: 2543
	public enum TrackPosition
	{
		// Token: 0x04003FD9 RID: 16345
		Next,
		// Token: 0x04003FDA RID: 16346
		Prev
	}

	// Token: 0x020009F0 RID: 2544
	public enum TrackOrientation
	{
		// Token: 0x04003FDC RID: 16348
		Same,
		// Token: 0x04003FDD RID: 16349
		Reverse
	}

	// Token: 0x020009F1 RID: 2545
	public class ConnectedTrackInfo
	{
		// Token: 0x0600519F RID: 20895 RVA: 0x001D5D7C File Offset: 0x001D3F7C
		public ConnectedTrackInfo(global::TrainTrackSpline track, global::TrainTrackSpline.TrackOrientation orientation, float angle)
		{
			this.track = track;
			this.orientation = orientation;
			this.angle = angle;
		}

		// Token: 0x04003FDE RID: 16350
		public readonly global::TrainTrackSpline track;

		// Token: 0x04003FDF RID: 16351
		public readonly global::TrainTrackSpline.TrackOrientation orientation;

		// Token: 0x04003FE0 RID: 16352
		public readonly float angle;
	}

	// Token: 0x020009F2 RID: 2546
	public enum DistanceType
	{
		// Token: 0x04003FE2 RID: 16354
		SplineDistance,
		// Token: 0x04003FE3 RID: 16355
		WorldDistance
	}

	// Token: 0x020009F3 RID: 2547
	public interface ITrainTrackUser
	{
		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x060051A0 RID: 20896
		Vector3 Position { get; }

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x060051A1 RID: 20897
		float FrontWheelSplineDist { get; }

		// Token: 0x060051A2 RID: 20898
		Vector3 GetWorldVelocity();

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x060051A3 RID: 20899
		global::TrainCar.TrainCarType CarType { get; }
	}

	// Token: 0x020009F4 RID: 2548
	public struct MoveRequest
	{
		// Token: 0x060051A4 RID: 20900 RVA: 0x001D5D9C File Offset: 0x001D3F9C
		public float ProjectEndDist(bool facingForward)
		{
			if (!facingForward)
			{
				return this.distAlongSpline - this.maxMoveDist;
			}
			return this.distAlongSpline + this.maxMoveDist;
		}

		// Token: 0x060051A5 RID: 20901 RVA: 0x001D5DBC File Offset: 0x001D3FBC
		public MoveRequest(float distAlongSpline, float maxMoveDist, global::TrainTrackSpline.MoveRequest.SplineAction onSpline, global::TrainTrackSpline.TrackRequest trackRequest)
		{
			this.distAlongSpline = distAlongSpline;
			this.maxMoveDist = maxMoveDist;
			this.onSpline = onSpline;
			this.trackRequest = trackRequest;
			this.totalDistMoved = 0f;
		}

		// Token: 0x04003FE4 RID: 16356
		public float distAlongSpline;

		// Token: 0x04003FE5 RID: 16357
		public float maxMoveDist;

		// Token: 0x04003FE6 RID: 16358
		public global::TrainTrackSpline.MoveRequest.SplineAction onSpline;

		// Token: 0x04003FE7 RID: 16359
		public global::TrainTrackSpline.TrackRequest trackRequest;

		// Token: 0x04003FE8 RID: 16360
		public float totalDistMoved;

		// Token: 0x020009F5 RID: 2549
		// (Invoke) Token: 0x060051A7 RID: 20903
		public delegate global::TrainTrackSpline.MoveResult SplineAction(global::TrainTrackSpline.MoveResult result, global::TrainTrackSpline.MoveRequest request, global::TrainTrackSpline spline, float splineLength);
	}

	// Token: 0x020009F6 RID: 2550
	public struct TrackRequest
	{
		// Token: 0x060051AA RID: 20906 RVA: 0x001D5DE8 File Offset: 0x001D3FE8
		public TrackRequest(global::TrainTrackSpline.TrackSelection trackSelection, global::TrainTrackSpline preferredAltA, global::TrainTrackSpline preferredAltB)
		{
			this.trackSelection = trackSelection;
			this.preferredAltA = preferredAltA;
			this.preferredAltB = preferredAltB;
		}

		// Token: 0x04003FE9 RID: 16361
		public global::TrainTrackSpline.TrackSelection trackSelection;

		// Token: 0x04003FEA RID: 16362
		public global::TrainTrackSpline preferredAltA;

		// Token: 0x04003FEB RID: 16363
		public global::TrainTrackSpline preferredAltB;
	}

	// Token: 0x020009F7 RID: 2551
	public struct MoveResult
	{
		// Token: 0x04003FEC RID: 16364
		public global::TrainTrackSpline spline;

		// Token: 0x04003FED RID: 16365
		public float distAlongSpline;

		// Token: 0x04003FEE RID: 16366
		public bool atEndOfLine;

		// Token: 0x04003FEF RID: 16367
		public global::TrainSignal signal;

		// Token: 0x04003FF0 RID: 16368
		public float totalDistMoved;
	}
}
