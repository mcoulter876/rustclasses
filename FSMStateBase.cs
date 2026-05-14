using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018C4 RID: 6340
	public abstract class FSMStateBase
	{
		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06009215 RID: 37397 RVA: 0x00340C7C File Offset: 0x0033EE7C
		// (set) Token: 0x06009216 RID: 37398 RVA: 0x00340CB4 File Offset: 0x0033EEB4
		public string Name
		{
			get
			{
				if (string.IsNullOrEmpty(this._Name))
				{
					this._Name = base.GetType().Name.Replace("State_", "");
				}
				return this._Name;
			}
			set
			{
				this._Name = value;
			}
		}

		// Token: 0x06009217 RID: 37399 RVA: 0x00340CC0 File Offset: 0x0033EEC0
		public virtual EFSMStateStatus OnStateEnter()
		{
			return EFSMStateStatus.None;
		}

		// Token: 0x06009218 RID: 37400 RVA: 0x00340CC4 File Offset: 0x0033EEC4
		public virtual EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			return EFSMStateStatus.None;
		}

		// Token: 0x06009219 RID: 37401 RVA: 0x00340CC8 File Offset: 0x0033EEC8
		public virtual void OnStateExit()
		{
		}

		// Token: 0x0600921A RID: 37402 RVA: 0x00340CCC File Offset: 0x0033EECC
		protected T GetRootFSM<T>() where T : FSMComponent
		{
			return this.Owner.GetComponent<T>();
		}

		// Token: 0x0600921B RID: 37403 RVA: 0x00340CDC File Offset: 0x0033EEDC
		public virtual FSMStateBase Clone()
		{
			FSMStateBase fsmstateBase = (FSMStateBase)base.MemberwiseClone();
			fsmstateBase.transitions = new List<ValueTuple<FSMTransitionBase, FSMStateBase>>();
			fsmstateBase.endTransitions = new List<ValueTuple<FSMTransitionBase, FSMStateBase, EFSMStateStatus>>();
			return fsmstateBase;
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x0600921C RID: 37404 RVA: 0x00340D00 File Offset: 0x0033EF00
		protected SenseComponent Senses
		{
			get
			{
				SenseComponent result;
				if ((result = this._senses) == null)
				{
					result = (this._senses = this.Owner.GetComponent<SenseComponent>());
				}
				return result;
			}
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x0600921D RID: 37405 RVA: 0x00340D2C File Offset: 0x0033EF2C
		protected LimitedTurnNavAgent Agent
		{
			get
			{
				LimitedTurnNavAgent result;
				if ((result = this._agent) == null)
				{
					result = (this._agent = this.Owner.GetComponent<LimitedTurnNavAgent>());
				}
				return result;
			}
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x0600921E RID: 37406 RVA: 0x00340D58 File Offset: 0x0033EF58
		protected RootMotionPlayer AnimPlayer
		{
			get
			{
				RootMotionPlayer result;
				if ((result = this._animPlayer) == null)
				{
					result = (this._animPlayer = this.Owner.GetComponent<RootMotionPlayer>());
				}
				return result;
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x0600921F RID: 37407 RVA: 0x00340D84 File Offset: 0x0033EF84
		protected BlackboardComponent Blackboard
		{
			get
			{
				BlackboardComponent result;
				if ((result = this._blackboard) == null)
				{
					result = (this._blackboard = this.Owner.GetComponent<BlackboardComponent>());
				}
				return result;
			}
		}

		// Token: 0x06009220 RID: 37408 RVA: 0x00340DB0 File Offset: 0x0033EFB0
		public void FindAncestry(List<FSMStateBase> ancestry)
		{
			using (TimeWarning.New("FindAncestry", 0))
			{
				this.FindAncestryRecursive(ancestry);
			}
		}

		// Token: 0x06009221 RID: 37409 RVA: 0x00340DEC File Offset: 0x0033EFEC
		private void FindAncestryRecursive(List<FSMStateBase> ancestry)
		{
			FSMStateBase fsmstateBase = this.parent;
			if (fsmstateBase != null)
			{
				fsmstateBase.FindAncestryRecursive(ancestry);
			}
			ancestry.Add(this);
		}

		// Token: 0x06009222 RID: 37410 RVA: 0x00340E08 File Offset: 0x0033F008
		public FSMStateBase AddEndTransition(FSMStateBase dstState, FSMTransitionBase transition = null)
		{
			if (this.endTransitions == null)
			{
				this.endTransitions = new List<ValueTuple<FSMTransitionBase, FSMStateBase, EFSMStateStatus>>();
			}
			this.endTransitions.Add(new ValueTuple<FSMTransitionBase, FSMStateBase, EFSMStateStatus>(transition, dstState, EFSMStateStatus.Success | EFSMStateStatus.Failure));
			return this;
		}

		// Token: 0x06009223 RID: 37411 RVA: 0x00340E34 File Offset: 0x0033F034
		public FSMStateBase AddFailureTransition(FSMStateBase dstState, FSMTransitionBase transition = null)
		{
			if (this.endTransitions == null)
			{
				this.endTransitions = new List<ValueTuple<FSMTransitionBase, FSMStateBase, EFSMStateStatus>>();
			}
			this.endTransitions.Add(new ValueTuple<FSMTransitionBase, FSMStateBase, EFSMStateStatus>(transition, dstState, EFSMStateStatus.Failure));
			return this;
		}

		// Token: 0x06009224 RID: 37412 RVA: 0x00340E60 File Offset: 0x0033F060
		public FSMStateBase AddTickTransition(FSMStateBase dstState, FSMTransitionBase transition)
		{
			if (this.transitions == null)
			{
				this.transitions = new List<ValueTuple<FSMTransitionBase, FSMStateBase>>();
			}
			this.transitions.Add(new ValueTuple<FSMTransitionBase, FSMStateBase>(transition, dstState));
			return this;
		}

		// Token: 0x06009225 RID: 37413 RVA: 0x00340E88 File Offset: 0x0033F088
		public FSMStateBase AddTickBranchingTrans(FSMStateBase dstState1, FSMTransitionBase sharedTransition, FSMStateBase dstState2, FSMTransitionBase dstState2Trans)
		{
			if (this.transitions == null)
			{
				this.transitions = new List<ValueTuple<FSMTransitionBase, FSMStateBase>>();
			}
			this.transitions.Add(new ValueTuple<FSMTransitionBase, FSMStateBase>(new Trans_And
			{
				sharedTransition,
				dstState2Trans
			}, dstState2));
			this.transitions.Add(new ValueTuple<FSMTransitionBase, FSMStateBase>(sharedTransition, dstState1));
			return this;
		}

		// Token: 0x06009226 RID: 37414 RVA: 0x00340EE0 File Offset: 0x0033F0E0
		public FSMStateBase AddChild(FSMStateBase child)
		{
			child.parent = this;
			return child;
		}

		// Token: 0x06009227 RID: 37415 RVA: 0x00340EEC File Offset: 0x0033F0EC
		public FSMStateBase AddChildren(FSMStateBase child1, FSMStateBase child2 = null, FSMStateBase child3 = null, FSMStateBase child4 = null, FSMStateBase child5 = null, FSMStateBase child6 = null, FSMStateBase child7 = null, FSMStateBase child8 = null, FSMStateBase child9 = null, FSMStateBase child10 = null)
		{
			this.AddChild(child1);
			if (child2 != null)
			{
				this.AddChild(child2);
			}
			if (child3 != null)
			{
				this.AddChild(child3);
			}
			if (child4 != null)
			{
				this.AddChild(child4);
			}
			if (child5 != null)
			{
				this.AddChild(child5);
			}
			if (child6 != null)
			{
				this.AddChild(child6);
			}
			if (child7 != null)
			{
				this.AddChild(child7);
			}
			if (child8 != null)
			{
				this.AddChild(child8);
			}
			if (child9 != null)
			{
				this.AddChild(child9);
			}
			if (child10 != null)
			{
				this.AddChild(child10);
			}
			return this;
		}

		// Token: 0x06009228 RID: 37416 RVA: 0x00340F74 File Offset: 0x0033F174
		public static FSMStateBase operator +(FSMStateBase parent, FSMStateBase child)
		{
			parent.AddChild(child);
			return parent;
		}

		// Token: 0x04008C0A RID: 35850
		[NonSerialized]
		public global::BaseEntity Owner;

		// Token: 0x04008C0B RID: 35851
		[SerializeField]
		private string _Name;

		// Token: 0x04008C0C RID: 35852
		[NonSerialized]
		public FSMStateBase parent;

		// Token: 0x04008C0D RID: 35853
		[TupleElementNames(new string[]
		{
			"transition",
			"dstState"
		})]
		public List<ValueTuple<FSMTransitionBase, FSMStateBase>> transitions = new List<ValueTuple<FSMTransitionBase, FSMStateBase>>();

		// Token: 0x04008C0E RID: 35854
		[TupleElementNames(new string[]
		{
			"transition",
			"dstState",
			"status"
		})]
		public List<ValueTuple<FSMTransitionBase, FSMStateBase, EFSMStateStatus>> endTransitions = new List<ValueTuple<FSMTransitionBase, FSMStateBase, EFSMStateStatus>>();

		// Token: 0x04008C0F RID: 35855
		private SenseComponent _senses;

		// Token: 0x04008C10 RID: 35856
		private LimitedTurnNavAgent _agent;

		// Token: 0x04008C11 RID: 35857
		private RootMotionPlayer _animPlayer;

		// Token: 0x04008C12 RID: 35858
		private BlackboardComponent _blackboard;
	}
}
