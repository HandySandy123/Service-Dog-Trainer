using UnityEngine;

namespace Script
{
    public abstract  class InteractableObject : TrackableObject
    {
        protected Rigidbody rb;

        private void OnEnable()
        {
            SystemManager.InteractLeft += Interact;
            SystemManager.InteractRight += Interact;
            SystemManager.InteractLeftReleased += stopInteract;
            SystemManager.InteractRightReleased += stopInteract;
        }

        private void OnDisable()
        {
            SystemManager.InteractLeft -= Interact;
            SystemManager.InteractRight -= Interact;
            SystemManager.InteractLeftReleased -= stopInteract;
            SystemManager.InteractRightReleased -= stopInteract;
        }

        public void Interact(Vector3 position, Hand hand)
        {
            if (hand.trackedItem != this) return;
            Debug.Log("Interact " + name);
            activateRigidbody(false);
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeAll;
            transform.position = position;
            hand.setChild(this.transform, true);
        }
        public void stopInteract(Vector3 position, Hand hand)
        {
            Debug.Log("Release " + name);
            activateRigidbody(true);
            rb.useGravity = true;
            rb.constraints = RigidbodyConstraints.None;
            hand.setChild(this.transform, false);
        }
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            gameObject.tag = "InteractableObject";
            rb = GetComponent<Rigidbody>();
        }

        protected void activateRigidbody(bool activate)
        {
            rb.useGravity = activate;
        }
    }
}
