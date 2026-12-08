using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BuildingPiece : MonoBehaviour
{
    private XRGrabInteractable grabInteractable;
    private Rigidbody objectRigidBody;
    private Collider objectCollider;

    public Transform buildingZone;
    public Transform buildingStructure;

    [Header("Snapping Settings")]
    public float snapRadius = 1.5f;

    private bool isPartOfStructure;
    private bool isConnecting;
    private bool isGrabbed;

    private void Awake()
    {
        objectCollider = GetComponent<Collider>();
        objectRigidBody = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();

        if (grabInteractable != null)
        {
            grabInteractable.selectExited.AddListener(OnReleased);
            grabInteractable.selectEntered.AddListener(OnPickUp);
        }
    }

    private void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectExited.RemoveListener(OnReleased);
            grabInteractable.selectEntered.RemoveListener(OnPickUp);
        }
    }

    private void OnPickUp(SelectEnterEventArgs args)
    {
        isGrabbed = true;

        if (objectRigidBody != null)
            objectRigidBody.isKinematic = false;
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        isGrabbed = false;

        if (isPartOfStructure || isConnecting)
            return;

        StartCoroutine(DelayedSnap());
    }

    private IEnumerator DelayedSnap()
    {
        yield return new WaitForFixedUpdate();

        if (isGrabbed || isPartOfStructure || isConnecting)
            yield break;

        if (objectRigidBody != null)
            objectRigidBody.isKinematic = true;

        SnapToGrid();

        if (!isPartOfStructure && objectRigidBody != null)
        {
            objectRigidBody.isKinematic = false;
            objectRigidBody.linearVelocity = Vector3.zero;
            objectRigidBody.angularVelocity = Vector3.zero;
        }
    }

    private void SnapToGrid()
    {
        Collider[] nearbyColliders = Physics.OverlapSphere(
            transform.position,
            snapRadius,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide
        );

        BuildingPiece hitPiece = null;
        float closestDistance = float.MaxValue;

        foreach (Collider nearbyCollider in nearbyColliders)
        {
            BuildingPiece piece = nearbyCollider.GetComponentInParent<BuildingPiece>();

            if (piece == null || piece == this || piece.isGrabbed)
                continue;

            float distance = Vector3.Distance(transform.position, piece.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                hitPiece = piece;
            }
        }

        if (hitPiece == null)
        {
            Debug.Log($"{name}: No BuildingPiece found within {snapRadius}m.");
            return;
        }

        Debug.Log($"{name}: Snapping to {hitPiece.name}!");

        Quaternion relativeRot = Quaternion.Inverse(hitPiece.transform.rotation) * transform.rotation;
        Vector3 relativeEuler = relativeRot.eulerAngles;
        Vector3 snappedEuler = new Vector3(
            Mathf.Round(relativeEuler.x / 90f) * 90f,
            Mathf.Round(relativeEuler.y / 90f) * 90f,
            Mathf.Round(relativeEuler.z / 90f) * 90f
        );
        transform.rotation = hitPiece.transform.rotation * Quaternion.Euler(snappedEuler);
        Physics.SyncTransforms();

        Vector3 localDirection = hitPiece.transform.InverseTransformDirection(
            transform.position - hitPiece.transform.position
        );

        if (Mathf.Abs(localDirection.x) > Mathf.Abs(localDirection.y) &&
            Mathf.Abs(localDirection.x) > Mathf.Abs(localDirection.z))
        {
            localDirection = new Vector3(Mathf.Sign(localDirection.x), 0, 0);
        }
        else if (Mathf.Abs(localDirection.y) > Mathf.Abs(localDirection.z))
        {
            localDirection = new Vector3(0, Mathf.Sign(localDirection.y), 0);
        }
        else
        {
            localDirection = new Vector3(0, 0, Mathf.Sign(localDirection.z));
        }

        Vector3 direction = hitPiece.transform.TransformDirection(localDirection);

        Vector3 farPointOnHit = hitPiece.transform.position + direction * 10f;
        Vector3 hitSurfacePoint = hitPiece.objectCollider.ClosestPoint(farPointOnHit);

        Vector3 farPointOnSelf = transform.position - direction * 10f;
        Vector3 selfSurfacePoint = objectCollider.ClosestPoint(farPointOnSelf);

        Vector3 selfPivotToSurface = selfSurfacePoint - transform.position;
        transform.position = hitSurfacePoint - selfPivotToSurface;

        ConnectToStructure(hitPiece);
    }

    private void ConnectToStructure(BuildingPiece hitPiece)
    {
        if (isConnecting || hitPiece.isConnecting)
            return;

        isConnecting = true;
        hitPiece.isConnecting = true;

        Transform structure = hitPiece.buildingStructure;

        if (structure == null)
        {
            GameObject newStructure = new GameObject("BuildingStructure");
            structure = newStructure.transform;
            structure.position = hitPiece.transform.position;

            Rigidbody body = newStructure.AddComponent<Rigidbody>();
            body.useGravity = true;
            body.isKinematic = true;
        }

        buildingStructure = structure;
        hitPiece.buildingStructure = structure;

        transform.SetParent(structure, true);
        hitPiece.transform.SetParent(structure, true);

        DisableIndividualInteraction();
        hitPiece.DisableIndividualInteraction();

        isPartOfStructure = true;
        hitPiece.isPartOfStructure = true;

        StartCoroutine(FinishConnection(structure, hitPiece));
    }


    private IEnumerator FinishConnection(Transform structure, BuildingPiece hitPiece)
    {
        yield return null;
        yield return new WaitForFixedUpdate();

        Physics.SyncTransforms();

        Rigidbody body = structure.GetComponent<Rigidbody>();
        body.useGravity = true;
        body.detectCollisions = true;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.isKinematic = false;

        isConnecting = false;
        hitPiece.isConnecting = false;
    }


    private void DisableIndividualInteraction()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectExited.RemoveListener(OnReleased);
            grabInteractable.selectEntered.RemoveListener(OnPickUp);
            Destroy(grabInteractable);
            grabInteractable = null;
        }

        if (objectRigidBody != null)
        {
            Destroy(objectRigidBody);
            objectRigidBody = null;
        }
    }

    public void DetachFromStructure()
    {
        if (buildingStructure == null)
            return;

        Transform oldStructure = buildingStructure;

        transform.SetParent(null, true);

        buildingStructure = null;
        isPartOfStructure = false;

        objectRigidBody = gameObject.AddComponent<Rigidbody>();
        objectRigidBody.useGravity = true;
        objectRigidBody.isKinematic = false;

        grabInteractable = gameObject.AddComponent<XRGrabInteractable>();
        grabInteractable.selectExited.AddListener(OnReleased);
        grabInteractable.selectEntered.AddListener(OnPickUp);

        StartCoroutine(RefreshRemainingStructure(oldStructure));
    }

    private IEnumerator RefreshRemainingStructure(Transform structure)
    {
        yield return null;
        yield return new WaitForFixedUpdate();

        if (structure == null)
            yield break;

        if (structure.childCount <= 1)
        {
            if (structure.childCount == 1)
            {
                BuildingPiece lastPiece = structure.GetChild(0).GetComponent<BuildingPiece>();
                if (lastPiece != null)
                    lastPiece.DetachFromStructure();
            }
            Destroy(structure.gameObject);
        }
    }

}
