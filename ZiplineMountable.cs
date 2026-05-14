using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000324 RID: 804
public class ZiplineMountable : global::BaseMountable
{
	// Token: 0x06003362 RID: 13154 RVA: 0x0014B260 File Offset: 0x00149460
	public Vector3 ProcessBezierMovement(float distanceToTravel)
	{
		if (this.linePoints == null)
		{
			return Vector3.zero;
		}
		float num = 0f;
		for (int i = 0; i < this.linePoints.Count - 1; i++)
		{
			float num2 = Vector3.Distance(this.linePoints[i], this.linePoints[i + 1]);
			if (num + num2 > distanceToTravel)
			{
				float t = Mathf.Clamp((distanceToTravel - num) / num2, 0f, 1f);
				return Vector3.Lerp(this.linePoints[i], this.linePoints[i + 1], t);
			}
			num += num2;
		}
		return this.linePoints[this.linePoints.Count - 1];
	}

	// Token: 0x06003363 RID: 13155 RVA: 0x0014B314 File Offset: 0x00149514
	public Vector3 GetLineEndPoint(bool applyDismountOffset = false)
	{
		if (applyDismountOffset && this.linePoints != null)
		{
			List<Vector3> list = this.linePoints;
			Vector3 a = list[list.Count - 2];
			List<Vector3> list2 = this.linePoints;
			Vector3 normalized = (a - list2[list2.Count - 1]).normalized;
			List<Vector3> list3 = this.linePoints;
			return list3[list3.Count - 1] + normalized * 1.5f;
		}
		List<Vector3> list4 = this.linePoints;
		if (list4 == null)
		{
			return Vector3.zero;
		}
		return list4[list4.Count - 1];
	}

	// Token: 0x06003364 RID: 13156 RVA: 0x0014B3A4 File Offset: 0x001495A4
	public Vector3 GetNextLinePoint(Transform forTransform)
	{
		Vector3 position = forTransform.position;
		Vector3 forward = forTransform.forward;
		for (int i = 1; i < this.linePoints.Count - 1; i++)
		{
			Vector3 normalized = (this.linePoints[i + 1] - position).normalized;
			Vector3 normalized2 = (this.linePoints[i - 1] - position).normalized;
			float num = Vector3.Dot(forward, normalized);
			float num2 = Vector3.Dot(forward, normalized2);
			if (num > 0f && num2 < 0f)
			{
				return this.linePoints[i + 1];
			}
		}
		return this.GetLineEndPoint(false);
	}

	// Token: 0x06003365 RID: 13157 RVA: 0x0014B454 File Offset: 0x00149654
	public override void ResetState()
	{
		base.ResetState();
		this.additiveValue = 0f;
		this.currentTravelDistance = 0f;
		this.hasEnded = false;
		this.linePoints = null;
	}

	// Token: 0x06003366 RID: 13158 RVA: 0x0014B480 File Offset: 0x00149680
	public override float AntiHackVelocity()
	{
		return this.MoveSpeed + this.ForwardAdditive;
	}

	// Token: 0x06003367 RID: 13159 RVA: 0x0014B490 File Offset: 0x00149690
	public void SetDestination(List<Vector3> targetLinePoints, Vector3 lineStartPos, Quaternion lineStartRot)
	{
		this.linePoints = targetLinePoints;
		this.currentTravelDistance = 0f;
		this.mountTime = 0f;
		global::GamePhysics.OverlapSphere(base.transform.position, 6f, this.ignoreColliders, 1084293377, QueryTriggerInteraction.Ignore);
		this.startPosition = base.transform.position;
		this.startRotation = base.transform.rotation;
		this.lastSafePosition = this.startPosition;
		this.endPosition = lineStartPos;
		this.endRotation = lineStartRot;
		this.elapsedMoveTime = 0f;
		this.isAnimatingIn = true;
		base.InvokeRepeating(new Action(this.MovePlayerToPosition), 0f, 0f);
	}

	// Token: 0x06003368 RID: 13160 RVA: 0x0014B54C File Offset: 0x0014974C
	private void Update()
	{
		if (this.linePoints == null || base.isClient)
		{
			return;
		}
		if (this.isAnimatingIn)
		{
			return;
		}
		if (this.hasEnded)
		{
			return;
		}
		float num = (this.MoveSpeed + this.additiveValue * this.ForwardAdditive) * Mathf.Clamp(this.mountTime / this.SpeedUpTime, 0f, 1f) * UnityEngine.Time.smoothDeltaTime;
		this.currentTravelDistance += num;
		Vector3 vector = this.ProcessBezierMovement(this.currentTravelDistance);
		List<RaycastHit> list = Facepunch.Pool.Get<List<RaycastHit>>();
		Vector3 position = vector.WithY(vector.y - this.ZipCollider.height * 0.6f);
		Vector3 position2 = vector;
		global::GamePhysics.CapsuleSweep(position, position2, 0.5f, base.transform.forward, num, list, 1084293377, QueryTriggerInteraction.Ignore);
		foreach (RaycastHit raycastHit in list)
		{
			if (!(raycastHit.collider == this.ZipCollider) && !this.ignoreColliders.Contains(raycastHit.collider) && !(raycastHit.collider.GetComponentInParent<global::PowerlineNode>() != null) && !(raycastHit.collider.GetComponent<global::TreeEntity>() != null) && !(raycastHit.collider.GetComponentInParent<global::TreeEntity>() != null))
			{
				global::ZiplineMountable componentInParent = raycastHit.collider.GetComponentInParent<global::ZiplineMountable>();
				if (componentInParent != null)
				{
					componentInParent.EndZipline();
				}
				Vector3 vector2;
				if (!this.GetDismountPosition(this.GetMounted(), out vector2, true))
				{
					base.transform.position = this.lastSafePosition;
				}
				this.EndZipline();
				Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
				return;
			}
		}
		Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
		if (Vector3.Distance(vector, this.GetLineEndPoint(false)) < 0.1f)
		{
			base.transform.position = this.GetLineEndPoint(true);
			this.hasEnded = true;
			return;
		}
		Vector3 vector3;
		if (Vector3.Distance(this.lastSafePosition, base.transform.position) > 0.5f && this.GetDismountPosition(this.GetMounted(), out vector3, true))
		{
			this.lastSafePosition = base.transform.position;
		}
		Vector3 normalized = (vector - base.transform.position.WithY(vector.y)).normalized;
		base.transform.position = Vector3.Lerp(base.transform.position, vector, UnityEngine.Time.deltaTime * 12f);
		base.transform.forward = normalized;
	}

	// Token: 0x06003369 RID: 13161 RVA: 0x0014B7E8 File Offset: 0x001499E8
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PlayerServerInput(inputState, player);
		if (this.linePoints == null)
		{
			return;
		}
		if (this.hasEnded)
		{
			Vector3 vector;
			if (!this.GetDismountPosition(this.GetMounted(), out vector, true))
			{
				base.transform.position = this.lastSafePosition;
			}
			this.EndZipline();
			return;
		}
		Vector3 position = base.transform.position;
		float num = (this.GetNextLinePoint(base.transform).y < position.y + 0.1f && inputState.IsDown(global::BUTTON.FORWARD)) ? 1f : 0f;
		this.additiveValue = Mathf.MoveTowards(this.additiveValue, num, (float)ConVar.Server.tickrate * ((num > 0f) ? 4f : 2f));
		base.SetFlag(global::BaseEntity.Flags.Reserved1, this.additiveValue > 0.5f, false, true);
	}

	// Token: 0x0600336A RID: 13162 RVA: 0x0014B8C4 File Offset: 0x00149AC4
	public void EndZipline()
	{
		this.DismountAllPlayers();
	}

	// Token: 0x0600336B RID: 13163 RVA: 0x0014B8CC File Offset: 0x00149ACC
	public override void OnPlayerDismounted(global::BasePlayer player)
	{
		base.OnPlayerDismounted(player);
		if (!base.IsDestroyed)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x0600336C RID: 13164 RVA: 0x0014B8E4 File Offset: 0x00149AE4
	public override bool ValidDismountPosition(global::BasePlayer player, Vector3 disPos)
	{
		this.ZipCollider.enabled = false;
		bool result = base.ValidDismountPosition(player, disPos);
		this.ZipCollider.enabled = true;
		return result;
	}

	// Token: 0x0600336D RID: 13165 RVA: 0x0014B908 File Offset: 0x00149B08
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (this.linePoints == null)
		{
			return;
		}
		if (info.msg.ziplineMountable == null)
		{
			info.msg.ziplineMountable = Facepunch.Pool.Get<ProtoBuf.ZiplineMountable>();
		}
		info.msg.ziplineMountable.linePoints = Facepunch.Pool.Get<List<VectorData>>();
		foreach (Vector3 v in this.linePoints)
		{
			info.msg.ziplineMountable.linePoints.Add(v);
		}
	}

	// Token: 0x0600336E RID: 13166 RVA: 0x0014B9B4 File Offset: 0x00149BB4
	public void MovePlayerToPosition()
	{
		this.elapsedMoveTime += UnityEngine.Time.deltaTime;
		float num = Mathf.Clamp(this.elapsedMoveTime / this.MountEaseInTime, 0f, 1f);
		Vector3 localPosition = Vector3.Lerp(this.startPosition, this.endPosition, this.MountPositionCurve.Evaluate(num));
		Quaternion localRotation = Quaternion.Lerp(this.startRotation, this.endRotation, this.MountRotationCurve.Evaluate(num));
		base.transform.localPosition = localPosition;
		base.transform.localRotation = localRotation;
		if (num >= 1f)
		{
			this.isAnimatingIn = false;
			base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
			this.mountTime = 0f;
			base.CancelInvoke(new Action(this.MovePlayerToPosition));
		}
	}

	// Token: 0x0600336F RID: 13167 RVA: 0x0014BA84 File Offset: 0x00149C84
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer && old.HasFlag(global::BaseEntity.Flags.Busy) && !next.HasFlag(global::BaseEntity.Flags.Busy) && !base.IsDestroyed)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x04001E44 RID: 7748
	public float MoveSpeed = 4f;

	// Token: 0x04001E45 RID: 7749
	public float ForwardAdditive = 5f;

	// Token: 0x04001E46 RID: 7750
	public CapsuleCollider ZipCollider;

	// Token: 0x04001E47 RID: 7751
	public Transform ZiplineGrabRoot;

	// Token: 0x04001E48 RID: 7752
	public Transform LeftHandIkPoint;

	// Token: 0x04001E49 RID: 7753
	public Transform RightHandIkPoint;

	// Token: 0x04001E4A RID: 7754
	public float SpeedUpTime = 0.6f;

	// Token: 0x04001E4B RID: 7755
	public bool EditorHoldInPlace;

	// Token: 0x04001E4C RID: 7756
	private List<Vector3> linePoints;

	// Token: 0x04001E4D RID: 7757
	public const global::BaseEntity.Flags PushForward = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04001E4E RID: 7758
	public AnimationCurve MountPositionCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x04001E4F RID: 7759
	public AnimationCurve MountRotationCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x04001E50 RID: 7760
	public float MountEaseInTime = 0.5f;

	// Token: 0x04001E51 RID: 7761
	public const global::BaseEntity.Flags ShowHandle = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04001E52 RID: 7762
	public float additiveValue;

	// Token: 0x04001E53 RID: 7763
	public float currentTravelDistance;

	// Token: 0x04001E54 RID: 7764
	public TimeSince mountTime;

	// Token: 0x04001E55 RID: 7765
	private bool hasEnded;

	// Token: 0x04001E56 RID: 7766
	public List<Collider> ignoreColliders = new List<Collider>();

	// Token: 0x04001E57 RID: 7767
	private Vector3 lastSafePosition;

	// Token: 0x04001E58 RID: 7768
	public Vector3 startPosition = Vector3.zero;

	// Token: 0x04001E59 RID: 7769
	public Vector3 endPosition = Vector3.zero;

	// Token: 0x04001E5A RID: 7770
	public Quaternion startRotation = Quaternion.identity;

	// Token: 0x04001E5B RID: 7771
	public Quaternion endRotation = Quaternion.identity;

	// Token: 0x04001E5C RID: 7772
	public float elapsedMoveTime;

	// Token: 0x04001E5D RID: 7773
	public bool isAnimatingIn;
}
