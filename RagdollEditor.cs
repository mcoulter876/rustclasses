using System;
using UnityEngine;

// Token: 0x0200130D RID: 4877
public class RagdollEditor : SingletonComponent<global::RagdollEditor>
{
	// Token: 0x06007136 RID: 28982 RVA: 0x002804C8 File Offset: 0x0027E6C8
	private void OnGUI()
	{
		GUI.Box(new Rect((float)Screen.width * 0.5f - 2f, (float)Screen.height * 0.5f - 2f, 4f, 4f), "");
	}

	// Token: 0x06007137 RID: 28983 RVA: 0x00280508 File Offset: 0x0027E708
	protected override void Awake()
	{
		base.Awake();
	}

	// Token: 0x06007138 RID: 28984 RVA: 0x00280510 File Offset: 0x0027E710
	private void Update()
	{
		Camera.main.fieldOfView = 75f;
		if (Input.GetKey(KeyCode.Mouse1))
		{
			this.view.y = this.view.y + Input.GetAxisRaw("Mouse X") * 3f;
			this.view.x = this.view.x - Input.GetAxisRaw("Mouse Y") * 3f;
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}
		else
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}
		Camera.main.transform.rotation = Quaternion.Euler(this.view);
		Vector3 vector = Vector3.zero;
		if (Input.GetKey(KeyCode.W))
		{
			vector += Vector3.forward;
		}
		if (Input.GetKey(KeyCode.S))
		{
			vector += Vector3.back;
		}
		if (Input.GetKey(KeyCode.A))
		{
			vector += Vector3.left;
		}
		if (Input.GetKey(KeyCode.D))
		{
			vector += Vector3.right;
		}
		Camera.main.transform.position += base.transform.rotation * vector * 0.05f;
		if (Input.GetKeyDown(KeyCode.Mouse0))
		{
			this.StartGrab();
		}
		if (Input.GetKeyUp(KeyCode.Mouse0))
		{
			this.StopGrab();
		}
	}

	// Token: 0x06007139 RID: 28985 RVA: 0x00280660 File Offset: 0x0027E860
	private void FixedUpdate()
	{
		if (Input.GetKey(KeyCode.Mouse0))
		{
			this.UpdateGrab();
		}
	}

	// Token: 0x0600713A RID: 28986 RVA: 0x00280674 File Offset: 0x0027E874
	private void StartGrab()
	{
		RaycastHit raycastHit;
		if (!Physics.Raycast(base.transform.position, base.transform.forward, out raycastHit, 100f))
		{
			return;
		}
		this.grabbedRigid = raycastHit.collider.GetComponent<Rigidbody>();
		if (this.grabbedRigid == null)
		{
			return;
		}
		this.grabPos = this.grabbedRigid.transform.worldToLocalMatrix.MultiplyPoint(raycastHit.point);
		this.grabOffset = base.transform.worldToLocalMatrix.MultiplyPoint(raycastHit.point);
	}

	// Token: 0x0600713B RID: 28987 RVA: 0x0028070C File Offset: 0x0027E90C
	private void UpdateGrab()
	{
		if (this.grabbedRigid == null)
		{
			return;
		}
		Vector3 a = base.transform.TransformPoint(this.grabOffset);
		Vector3 vector = this.grabbedRigid.transform.TransformPoint(this.grabPos);
		Vector3 a2 = a - vector;
		this.grabbedRigid.AddForceAtPosition(a2 * 100f, vector, ForceMode.Acceleration);
	}

	// Token: 0x0600713C RID: 28988 RVA: 0x00280770 File Offset: 0x0027E970
	private void StopGrab()
	{
		this.grabbedRigid = null;
	}

	// Token: 0x040069CD RID: 27085
	private Vector3 view;

	// Token: 0x040069CE RID: 27086
	private Rigidbody grabbedRigid;

	// Token: 0x040069CF RID: 27087
	private Vector3 grabPos;

	// Token: 0x040069D0 RID: 27088
	private Vector3 grabOffset;
}
