using Fusion;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
   private Rigidbody rigidbody;
   private Vector3 moveDirection;

   public override void Spawned()
   {
      rigidbody = GetComponent<Rigidbody>();
   }

   public override void FixedUpdateNetwork()
   {
      if (Object.HasInputAuthority)
      {
         float x = Input.GetAxis("Horizontal");
         float y = Input.GetAxis("Vertical");
         
         moveDirection = new Vector3(x, 0, y);
         rigidbody.linearVelocity = moveDirection * 5f;
      }
   }
}
