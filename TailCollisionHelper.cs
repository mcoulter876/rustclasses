using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace FIMSpace.FTail
{
	// Token: 0x020016FE RID: 5886
	[AddComponentMenu("FImpossible Creations/Hidden/Tail Collision Helper")]
	public class TailCollisionHelper : MonoBehaviour
	{
		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06008787 RID: 34695 RVA: 0x00300610 File Offset: 0x002FE810
		// (set) Token: 0x06008788 RID: 34696 RVA: 0x00300618 File Offset: 0x002FE818
		internal Rigidbody RigBody { get; private set; }

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06008789 RID: 34697 RVA: 0x00300624 File Offset: 0x002FE824
		// (set) Token: 0x0600878A RID: 34698 RVA: 0x0030062C File Offset: 0x002FE82C
		internal Rigidbody2D RigBody2D { get; private set; }

		// Token: 0x0600878B RID: 34699 RVA: 0x00300638 File Offset: 0x002FE838
		internal TailCollisionHelper Init(bool addRigidbody = true, float mass = 1f, bool kinematic = false)
		{
			if (this.TailCollider2D == null)
			{
				if (addRigidbody)
				{
					Rigidbody rigidbody = base.GetComponent<Rigidbody>();
					if (!rigidbody)
					{
						rigidbody = base.gameObject.AddComponent<Rigidbody>();
					}
					rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
					rigidbody.useGravity = false;
					rigidbody.isKinematic = kinematic;
					rigidbody.constraints = RigidbodyConstraints.FreezeAll;
					rigidbody.mass = mass;
					this.RigBody = rigidbody;
				}
				else
				{
					this.RigBody = base.GetComponent<Rigidbody>();
					if (this.RigBody)
					{
						this.RigBody.mass = mass;
					}
				}
			}
			else if (addRigidbody)
			{
				Rigidbody2D rigidbody2D = base.GetComponent<Rigidbody2D>();
				if (!rigidbody2D)
				{
					rigidbody2D = base.gameObject.AddComponent<Rigidbody2D>();
				}
				rigidbody2D.interpolation = RigidbodyInterpolation2D.Interpolate;
				rigidbody2D.gravityScale = 0f;
				rigidbody2D.isKinematic = kinematic;
				rigidbody2D.constraints = RigidbodyConstraints2D.FreezeAll;
				rigidbody2D.mass = mass;
				this.RigBody2D = rigidbody2D;
			}
			else
			{
				this.RigBody2D = base.GetComponent<Rigidbody2D>();
				if (this.RigBody2D)
				{
					this.RigBody2D.mass = mass;
				}
			}
			return this;
		}

		// Token: 0x0600878C RID: 34700 RVA: 0x00300740 File Offset: 0x002FE940
		private void OnCollisionEnter(Collision collision)
		{
			if (this.ParentTail == null)
			{
				UnityEngine.Object.Destroy(this);
				return;
			}
			TailCollisionHelper component = collision.transform.GetComponent<TailCollisionHelper>();
			if (component)
			{
				if (!this.ParentTail.CollideWithOtherTails)
				{
					return;
				}
				if (component.ParentTail == this.ParentTail)
				{
					return;
				}
			}
			if (this.ParentTail._TransformsGhostChain.Contains(collision.transform))
			{
				return;
			}
			if (this.ParentTail.IgnoredColliders.Contains(collision.collider))
			{
				return;
			}
			this.ParentTail.CollisionDetection(this.Index, collision);
			this.previousCollision = collision.transform;
		}

		// Token: 0x0600878D RID: 34701 RVA: 0x003007E8 File Offset: 0x002FE9E8
		private void OnCollisionExit(Collision collision)
		{
			if (collision.transform == this.previousCollision)
			{
				this.ParentTail.ExitCollision(this.Index);
				this.previousCollision = null;
			}
		}

		// Token: 0x0600878E RID: 34702 RVA: 0x00300818 File Offset: 0x002FEA18
		private void OnTriggerEnter(Collider other)
		{
			if (other.isTrigger)
			{
				return;
			}
			if (this.ParentTail.IgnoreMeshColliders && other is MeshCollider)
			{
				return;
			}
			if (other is CharacterController)
			{
				return;
			}
			if (this.ParentTail._TransformsGhostChain.Contains(other.transform))
			{
				return;
			}
			if (this.ParentTail.IgnoredColliders.Contains(other))
			{
				return;
			}
			if (!this.ParentTail.CollideWithOtherTails && other.transform.GetComponent<TailCollisionHelper>())
			{
				return;
			}
			this.ParentTail.AddCollider(other);
		}

		// Token: 0x0600878F RID: 34703 RVA: 0x003008A8 File Offset: 0x002FEAA8
		private void OnTriggerExit(Collider other)
		{
			if (this.ParentTail.IncludedColliders.Contains(other) && !this.ParentTail.DynamicAlwaysInclude.Contains(other))
			{
				this.ParentTail.IncludedColliders.Remove(other);
			}
		}

		// Token: 0x06008790 RID: 34704 RVA: 0x003008E4 File Offset: 0x002FEAE4
		private void OnTriggerEnter2D(Collider2D other)
		{
			if (other.isTrigger)
			{
				return;
			}
			if (other is CompositeCollider2D)
			{
				return;
			}
			if (other is TilemapCollider2D)
			{
				return;
			}
			if (other is EdgeCollider2D)
			{
				return;
			}
			if (this.ParentTail._TransformsGhostChain.Contains(other.transform))
			{
				return;
			}
			if (this.ParentTail.IgnoredColliders2D.Contains(other))
			{
				return;
			}
			if (!this.ParentTail.CollideWithOtherTails && other.transform.GetComponent<TailCollisionHelper>())
			{
				return;
			}
			this.ParentTail.AddCollider(other);
		}

		// Token: 0x06008791 RID: 34705 RVA: 0x00300970 File Offset: 0x002FEB70
		private void OnTriggerExit2D(Collider2D other)
		{
			if (this.ParentTail.IncludedColliders2D.Contains(other) && !this.ParentTail.DynamicAlwaysInclude.Contains(other))
			{
				this.ParentTail.IncludedColliders2D.Remove(other);
			}
		}

		// Token: 0x04008164 RID: 33124
		public TailAnimator2 ParentTail;

		// Token: 0x04008165 RID: 33125
		public Collider TailCollider;

		// Token: 0x04008166 RID: 33126
		public Collider2D TailCollider2D;

		// Token: 0x04008167 RID: 33127
		public int Index;

		// Token: 0x0400816A RID: 33130
		private Transform previousCollision;
	}
}
