using UnityEngine;

[CreateAssetMenu(fileName = "GoatStats", menuName = "Bunny/Goat Stats")]
public class GoatStats : ScriptableObject
{
      public float triggerRange = 6f;
      public float fov = 90f;
        public float idleCooldown = 1.5f;

        public float windUp = 0.7f;
         public float turnSpeed = 8f;

        public float dashSpeed = 10f;
        public float dashDistance = 8f;
        public float hitRange = 1.2f;

        public float stunTime = 1f;
        public float returnSpeed = 3.5f;
        public float returnTurnSpeed = 720f;
        public float arriveDistance = 0.3f;

        public int stompsToDefeat = 2;


        
}