using UnityEngine;
using Yarn.Unity;

public class camFollow : MonoBehaviour
{
    [SerializeField] private Vector3 offset;
    [SerializeField] private float damping;

    public Transform target;
    private Vector3 vel = Vector3.zero;

    private void FixedUpdate()
    {
        Vector3 targetPosition = target.position + offset;

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref vel, damping);
    }

    [YarnCommand("cam_target")]
    public void newTarg(Transform newTarget)
    {
        target = newTarget;
    }
}
