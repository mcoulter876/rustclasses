using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Extend;
using Facepunch.Utility;
using Network;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000280 RID: 640
public class Ragdoll : global::EntityComponent<global::BaseEntity>, IPrefabPreProcess
{
	// Token: 0x060029B9 RID: 10681 RVA: 0x00107A50 File Offset: 0x00105C50
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Ragdoll.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170002D9 RID: 729
	// (get) Token: 0x060029BA RID: 10682 RVA: 0x00107A90 File Offset: 0x00105C90
	protected bool IsClient
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002DA RID: 730
	// (get) Token: 0x060029BB RID: 10683 RVA: 0x00107A94 File Offset: 0x00105C94
	protected bool isServer
	{
		get
		{
			return !this.IsClient;
		}
	}

	// Token: 0x060029BC RID: 10684 RVA: 0x00107AA0 File Offset: 0x00105CA0
	private void SetUpPhysics(bool isServer)
	{
		if (this.isSetUp)
		{
			return;
		}
		this.isSetUp = true;
		if (isServer != this.simOnServer)
		{
			return;
		}
		foreach (Joint joint in this.joints)
		{
			joint.enablePreprocessing = false;
		}
		foreach (CharacterJoint characterJoint in this.characterJoints)
		{
			characterJoint.enableProjection = true;
		}
		foreach (ConfigurableJoint configurableJoint in this.configurableJoints)
		{
			configurableJoint.projectionMode = JointProjectionMode.PositionAndRotation;
		}
		this.SetInterpolationMode(base.transform.parent, isServer);
		foreach (Rigidbody rigidbody in this.rigidbodies)
		{
			global::Ragdoll.SetCollisionMode(rigidbody, isServer);
			Rigidbody rigidbody2 = rigidbody;
			rigidbody2.excludeLayers |= 4608;
			rigidbody.angularDrag = 1f;
			rigidbody.drag = 1f;
			rigidbody.detectCollisions = true;
			if (isServer)
			{
				rigidbody.solverIterations = 40;
			}
			else
			{
				rigidbody.solverIterations = 20;
			}
			rigidbody.solverVelocityIterations = 10;
			rigidbody.maxDepenetrationVelocity = 2f;
			rigidbody.sleepThreshold = Mathf.Max(0.05f, UnityEngine.Physics.sleepThreshold);
			if (rigidbody.mass < 1f)
			{
				rigidbody.mass = 1f;
			}
			if (rigidbody.velocity.sqrMagnitude < 0.25f)
			{
				rigidbody.velocity += UnityEngine.Random.onUnitSphere * 2.5f;
			}
			if (rigidbody.angularVelocity.sqrMagnitude < 0.25f)
			{
				rigidbody.angularVelocity += UnityEngine.Random.onUnitSphere * 2.5f;
			}
		}
	}

	// Token: 0x060029BD RID: 10685 RVA: 0x00107D20 File Offset: 0x00105F20
	public void ParentChanging(global::BaseCorpse corpse, Transform newParent)
	{
		this.SetInterpolationMode(newParent, corpse.isServer);
	}

	// Token: 0x060029BE RID: 10686 RVA: 0x00107D30 File Offset: 0x00105F30
	private void SetInterpolationMode(Transform parent, bool isServer)
	{
		if (isServer != this.simOnServer)
		{
			return;
		}
		RigidbodyInterpolation interpolation;
		if (this.simOnServer)
		{
			interpolation = RigidbodyInterpolation.None;
		}
		else if (parent == null)
		{
			interpolation = RigidbodyInterpolation.Interpolate;
		}
		else if (this.AnyParentMoves(parent))
		{
			interpolation = RigidbodyInterpolation.None;
		}
		else
		{
			interpolation = RigidbodyInterpolation.Interpolate;
		}
		foreach (Rigidbody rigidbody in this.rigidbodies)
		{
			rigidbody.interpolation = interpolation;
		}
	}

	// Token: 0x060029BF RID: 10687 RVA: 0x00107DB4 File Offset: 0x00105FB4
	private bool AnyParentMoves(Transform parent)
	{
		while (parent != null)
		{
			global::BaseEntity component = parent.GetComponent<global::BaseEntity>();
			if (component != null && component.syncPosition)
			{
				return true;
			}
			parent = parent.parent;
		}
		return false;
	}

	// Token: 0x060029C0 RID: 10688 RVA: 0x00107DF0 File Offset: 0x00105FF0
	private static void SetCollisionMode(Rigidbody rigidBody, bool isServer)
	{
		int serverragdollmode = ConVar.Physics.serverragdollmode;
		if (serverragdollmode <= 0)
		{
			rigidBody.collisionDetectionMode = CollisionDetectionMode.Discrete;
		}
		if (serverragdollmode == 1)
		{
			rigidBody.collisionDetectionMode = CollisionDetectionMode.Continuous;
		}
		if (serverragdollmode == 2)
		{
			rigidBody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
		}
		if (serverragdollmode >= 3)
		{
			rigidBody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
		}
	}

	// Token: 0x060029C1 RID: 10689 RVA: 0x00107E24 File Offset: 0x00106024
	public void MoveRigidbodiesToRoot()
	{
		foreach (Transform transform in this.rbTransforms)
		{
			transform.SetParent(base.transform, true);
		}
	}

	// Token: 0x060029C2 RID: 10690 RVA: 0x00107E7C File Offset: 0x0010607C
	public override void LoadComponent(global::BaseNetworkable.LoadInfo info)
	{
		if (!this.simOnServer)
		{
			return;
		}
		if (info.msg.ragdoll != null && this.isServer)
		{
			for (int i = 0; i < this.rbTransforms.Count; i++)
			{
				this.rbTransforms[i].localPosition = Facepunch.Utility.Compression.UnpackVector3FromInt(info.msg.ragdoll.positions[i], -2f, 2f);
				this.rbTransforms[i].localEulerAngles = Facepunch.Utility.Compression.UnpackVector3FromInt(info.msg.ragdoll.rotations[i], -360f, 360f);
			}
		}
	}

	// Token: 0x060029C3 RID: 10691 RVA: 0x00107F30 File Offset: 0x00106130
	public void CopyTo(Skeleton to)
	{
		this.skeleton.CopyTo(to);
	}

	// Token: 0x060029C4 RID: 10692 RVA: 0x00107F40 File Offset: 0x00106140
	public void GetCurrentBoneState(GameObject[] bones, ref Vector3[] bonePos, ref Quaternion[] boneRot)
	{
		int num = bones.Length;
		bonePos = new Vector3[num];
		boneRot = new Quaternion[num];
		for (int i = 0; i < num; i++)
		{
			if (bones[i] != null)
			{
				Transform transform = bones[i].transform;
				bonePos[i] = transform.localPosition;
				boneRot[i] = transform.localRotation;
			}
		}
	}

	// Token: 0x170002DB RID: 731
	// (get) Token: 0x060029C5 RID: 10693 RVA: 0x00107FA0 File Offset: 0x001061A0
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060029C6 RID: 10694 RVA: 0x00107FA4 File Offset: 0x001061A4
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		this.joints.Clear();
		this.rbTransforms.Clear();
		this.characterJoints.Clear();
		this.configurableJoints.Clear();
		this.rigidbodies.Clear();
		this.colliders.Clear();
		base.GetComponentsInChildren<Rigidbody>(true, this.rigidbodies);
		for (int i = 0; i < this.rigidbodies.Count; i++)
		{
			if (!(this.rigidbodies[i].transform == base.transform))
			{
				this.rbTransforms.Add(this.rigidbodies[i].transform);
			}
		}
		base.GetComponentsInChildren<Joint>(true, this.joints);
		base.GetComponentsInChildren<CharacterJoint>(true, this.characterJoints);
		base.GetComponentsInChildren<ConfigurableJoint>(true, this.configurableJoints);
		base.GetComponentsInChildren<Collider>(true, this.colliders);
		this.rbTransforms.Sort((Transform t1, Transform t2) => t1.GetDepth().CompareTo(t2.GetDepth()));
		if (this.skeleton.Bones != null && this.skeleton.Bones.Length != 0)
		{
			this.GetCurrentBoneState(this.skeleton.Bones, ref this.genericBonePos, ref this.genericBoneRot);
			int num = this.skeleton.Bones.Length;
			this.boneIndex = new int[num];
			for (int j = 0; j < num; j++)
			{
				this.boneIndex[j] = -1;
				GameObject y = this.skeleton.Bones[j];
				for (int k = 0; k < this.rbTransforms.Count; k++)
				{
					if (this.rbTransforms[k].gameObject == y)
					{
						this.boneIndex[j] = k;
						break;
					}
				}
			}
		}
		if (clientside && this.simOnServer)
		{
			foreach (Joint obj in this.joints)
			{
				UnityEngine.Object.DestroyImmediate(obj, true);
			}
			foreach (Rigidbody obj2 in this.rigidbodies)
			{
				UnityEngine.Object.DestroyImmediate(obj2, true);
			}
		}
	}

	// Token: 0x060029C7 RID: 10695 RVA: 0x001081FC File Offset: 0x001063FC
	private void RemoveRootBoneOffset()
	{
		if (!this.simOnServer)
		{
			return;
		}
		Transform rootBone = this.model.rootBone;
		if (rootBone != null && !rootBone.HasComponent<Rigidbody>())
		{
			base.transform.position = rootBone.position;
			base.transform.rotation = rootBone.rotation;
			rootBone.localPosition = Vector3.zero;
			rootBone.localRotation = Quaternion.identity;
		}
	}

	// Token: 0x170002DC RID: 732
	// (get) Token: 0x060029C8 RID: 10696 RVA: 0x00108268 File Offset: 0x00106468
	public bool IsSleeping
	{
		get
		{
			return !this.rigidbodies[0].IsSleeping();
		}
	}

	// Token: 0x170002DD RID: 733
	// (get) Token: 0x060029C9 RID: 10697 RVA: 0x00108280 File Offset: 0x00106480
	public bool IsKinematic
	{
		get
		{
			return this.rigidbodies[0].isKinematic;
		}
	}

	// Token: 0x060029CA RID: 10698 RVA: 0x00108294 File Offset: 0x00106494
	public virtual void ServerInit()
	{
		if (this.simOnServer)
		{
			this.RemoveRootBoneOffset();
			base.InvokeRepeating(new Action(this.SyncJointsToClients), 0f, 0.1f);
		}
		else
		{
			this.MoveRigidbodiesToRoot();
		}
		this.SetUpPhysics(true);
	}

	// Token: 0x060029CB RID: 10699 RVA: 0x001082D0 File Offset: 0x001064D0
	public override void SaveComponent(global::BaseNetworkable.SaveInfo info)
	{
		if (!this.simOnServer)
		{
			return;
		}
		info.msg.ragdoll = Facepunch.Pool.Get<ProtoBuf.Ragdoll>();
		this.SetRagdollMessageVals(info.msg.ragdoll);
	}

	// Token: 0x060029CC RID: 10700 RVA: 0x001082FC File Offset: 0x001064FC
	public bool IsFullySleeping()
	{
		using (List<Rigidbody>.Enumerator enumerator = this.rigidbodies.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.IsSleeping())
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x060029CD RID: 10701 RVA: 0x00108358 File Offset: 0x00106558
	private void SyncJointsToClients()
	{
		if (!this.ShouldSyncJoints())
		{
			return;
		}
		using (ProtoBuf.Ragdoll ragdoll = Facepunch.Pool.Get<ProtoBuf.Ragdoll>())
		{
			this.SetRagdollMessageVals(ragdoll);
			base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("RPCSyncJoints"), ragdoll);
		}
	}

	// Token: 0x060029CE RID: 10702 RVA: 0x001083B0 File Offset: 0x001065B0
	private bool ShouldSyncJoints()
	{
		bool result = false;
		if (this.wasSyncingJoints)
		{
			if (!this.IsFullySleeping())
			{
				result = true;
			}
		}
		else
		{
			result = !this.primaryBody.IsSleeping();
		}
		this.wasSyncingJoints = result;
		return result;
	}

	// Token: 0x060029CF RID: 10703 RVA: 0x001083EC File Offset: 0x001065EC
	private void SetRagdollMessageVals(ProtoBuf.Ragdoll ragdollMsg)
	{
		List<int> list = Facepunch.Pool.Get<List<int>>();
		List<int> list2 = Facepunch.Pool.Get<List<int>>();
		foreach (Transform transform in this.rbTransforms)
		{
			int item = Facepunch.Utility.Compression.PackVector3ToInt(transform.localPosition, -2f, 2f);
			int item2 = Facepunch.Utility.Compression.PackVector3ToInt(transform.localEulerAngles, -360f, 360f);
			list.Add(item);
			list2.Add(item2);
		}
		ragdollMsg.time = base.baseEntity.GetNetworkTime();
		ragdollMsg.positions = list;
		ragdollMsg.rotations = list2;
	}

	// Token: 0x060029D0 RID: 10704 RVA: 0x001084A0 File Offset: 0x001066A0
	public void BecomeActive()
	{
		if (!this.IsKinematic)
		{
			return;
		}
		foreach (Rigidbody rigidbody in this.rigidbodies)
		{
			rigidbody.isKinematic = false;
			global::Ragdoll.SetCollisionMode(rigidbody, this.isServer);
			rigidbody.WakeUp();
			if (base.baseEntity != null && base.baseEntity.HasParent())
			{
				Rigidbody component = base.baseEntity.GetParentEntity().GetComponent<Rigidbody>();
				if (component != null)
				{
					rigidbody.velocity = component.velocity;
					rigidbody.angularVelocity = component.angularVelocity;
				}
			}
			foreach (Collider collider in this.colliders)
			{
				collider.gameObject.layer = 9;
			}
		}
	}

	// Token: 0x060029D1 RID: 10705 RVA: 0x001085A8 File Offset: 0x001067A8
	public void BecomeInactive()
	{
		if (this.IsKinematic)
		{
			return;
		}
		foreach (Rigidbody rigidbody in this.rigidbodies)
		{
			rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
			rigidbody.isKinematic = true;
		}
		foreach (Collider collider in this.colliders)
		{
			collider.gameObject.layer = 19;
		}
	}

	// Token: 0x040016D5 RID: 5845
	[Header("Ragdoll")]
	[Tooltip("If true, ragdoll physics are simulated on the server instead of the client")]
	public bool simOnServer;

	// Token: 0x040016D6 RID: 5846
	public float lerpToServerSimTime = 0.5f;

	// Token: 0x040016D7 RID: 5847
	public Transform eyeTransform;

	// Token: 0x040016D8 RID: 5848
	public Rigidbody primaryBody;

	// Token: 0x040016D9 RID: 5849
	[ReadOnly]
	public SpringJoint corpseJoint;

	// Token: 0x040016DA RID: 5850
	[SerializeField]
	private PhysicMaterial physicMaterial;

	// Token: 0x040016DB RID: 5851
	[SerializeField]
	private Skeleton skeleton;

	// Token: 0x040016DC RID: 5852
	[SerializeField]
	private global::Model model;

	// Token: 0x040016DD RID: 5853
	[ReadOnly]
	public List<Rigidbody> rigidbodies = new List<Rigidbody>();

	// Token: 0x040016DE RID: 5854
	[SerializeField]
	[ReadOnly]
	private List<Transform> rbTransforms = new List<Transform>();

	// Token: 0x040016DF RID: 5855
	[ReadOnly]
	[SerializeField]
	private List<Joint> joints = new List<Joint>();

	// Token: 0x040016E0 RID: 5856
	[SerializeField]
	[ReadOnly]
	private List<CharacterJoint> characterJoints = new List<CharacterJoint>();

	// Token: 0x040016E1 RID: 5857
	[ReadOnly]
	[SerializeField]
	private List<ConfigurableJoint> configurableJoints = new List<ConfigurableJoint>();

	// Token: 0x040016E2 RID: 5858
	[ReadOnly]
	[SerializeField]
	private List<Collider> colliders = new List<Collider>();

	// Token: 0x040016E3 RID: 5859
	[ReadOnly]
	[SerializeField]
	private int[] boneIndex;

	// Token: 0x040016E4 RID: 5860
	[SerializeField]
	[ReadOnly]
	private Vector3[] genericBonePos;

	// Token: 0x040016E5 RID: 5861
	[SerializeField]
	[ReadOnly]
	private Quaternion[] genericBoneRot;

	// Token: 0x040016E6 RID: 5862
	[SerializeField]
	private GameObject GibEffect;

	// Token: 0x040016E7 RID: 5863
	protected bool isSetUp;

	// Token: 0x040016E8 RID: 5864
	private const float MAX_JOINT_DIST = 2f;

	// Token: 0x040016E9 RID: 5865
	private bool wasSyncingJoints = true;
}
