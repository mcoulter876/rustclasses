using System;
using System.Linq;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018CD RID: 6349
	public abstract class FSMTransitionBase
	{
		// Token: 0x06009241 RID: 37441 RVA: 0x00341344 File Offset: 0x0033F544
		public virtual void Init(global::BaseEntity owner)
		{
			this.Owner = owner;
		}

		// Token: 0x06009242 RID: 37442 RVA: 0x00341350 File Offset: 0x0033F550
		public virtual void OnStateEnter()
		{
		}

		// Token: 0x06009243 RID: 37443 RVA: 0x00341354 File Offset: 0x0033F554
		public virtual void OnStateExit()
		{
		}

		// Token: 0x06009244 RID: 37444 RVA: 0x00341358 File Offset: 0x0033F558
		public virtual void OnTransitionTaken(FSMStateBase from, FSMStateBase to)
		{
		}

		// Token: 0x06009245 RID: 37445 RVA: 0x0034135C File Offset: 0x0033F55C
		public bool Evaluate()
		{
			if (!this.Inverted)
			{
				return this.EvaluateInternal();
			}
			return !this.EvaluateInternal();
		}

		// Token: 0x06009246 RID: 37446 RVA: 0x00341378 File Offset: 0x0033F578
		protected virtual bool EvaluateInternal()
		{
			return false;
		}

		// Token: 0x06009247 RID: 37447 RVA: 0x0034137C File Offset: 0x0033F57C
		public virtual string GetName()
		{
			return (this.Inverted ? "!" : "") + FSMTransitionBase.GetGenericTypeName(base.GetType());
		}

		// Token: 0x06009248 RID: 37448 RVA: 0x003413A4 File Offset: 0x0033F5A4
		protected static string GetGenericTypeName(Type type)
		{
			if (type.IsGenericType)
			{
				string name = type.Name;
				int length = name.IndexOf('`');
				return (name.Substring(0, length) + "<" + string.Join(", ", type.GetGenericArguments().Select(new Func<Type, string>(FSMTransitionBase.GetGenericTypeName))) + ">").Replace("Trans_", "");
			}
			return type.Name.Replace("Trans_", "");
		}

		// Token: 0x06009249 RID: 37449 RVA: 0x00341424 File Offset: 0x0033F624
		public virtual FSMTransitionBase Clone()
		{
			return (FSMTransitionBase)base.MemberwiseClone();
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x0600924A RID: 37450 RVA: 0x00341434 File Offset: 0x0033F634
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

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x0600924B RID: 37451 RVA: 0x00341460 File Offset: 0x0033F660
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

		// Token: 0x0600924C RID: 37452 RVA: 0x0034148C File Offset: 0x0033F68C
		public static Trans_And operator &(FSMTransitionBase lhs, FSMTransitionBase rhs)
		{
			return new Trans_And
			{
				lhs,
				rhs
			};
		}

		// Token: 0x0600924D RID: 37453 RVA: 0x003414A4 File Offset: 0x0033F6A4
		public static Trans_Or operator |(FSMTransitionBase lhs, FSMTransitionBase rhs)
		{
			return new Trans_Or
			{
				lhs,
				rhs
			};
		}

		// Token: 0x0600924E RID: 37454 RVA: 0x003414BC File Offset: 0x0033F6BC
		public static FSMTransitionBase operator ~(FSMTransitionBase instance)
		{
			instance.Inverted = !instance.Inverted;
			return instance;
		}

		// Token: 0x04008C23 RID: 35875
		[SerializeField]
		public bool Inverted;

		// Token: 0x04008C24 RID: 35876
		[NonSerialized]
		public global::BaseEntity Owner;

		// Token: 0x04008C25 RID: 35877
		private SenseComponent _senses;

		// Token: 0x04008C26 RID: 35878
		private LimitedTurnNavAgent _agent;
	}
}
