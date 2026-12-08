using UnityEngine;
using UnityEngine.InputSystem;

public class BuildingPieceSelector : MonoBehaviour
{
    public Transform controllerTransform;
    public BuildingPiece buildingPiece;
    public float maximumDetectionDistance = 10f;
    public InputActionReference detachPieceAction;

    private void Update()
    {
        DetectBuildingPiece();
    }

    private void OnEnable()
    {
        if (detachPieceAction != null)
        {
            detachPieceAction.action.Enable();
            detachPieceAction.action.performed += OnDetachPiece;
        }
    }

    private void OnDisable()
    {
        if (detachPieceAction != null)
        {
            detachPieceAction.action.performed -= OnDetachPiece;
            detachPieceAction.action.Disable();
        }
    }

    private void DetectBuildingPiece()
    {
        if (controllerTransform == null)
            return;

        if (Physics.Raycast(controllerTransform.position, controllerTransform.forward, out RaycastHit hit,
                maximumDetectionDistance))
        {
            buildingPiece = hit.collider.GetComponentInParent<BuildingPiece>();
        }
        else
        {
            buildingPiece = null;
        }
    }

    private void OnDetachPiece(InputAction.CallbackContext context)
    {
        if (buildingPiece == null || buildingPiece.buildingStructure == null)
            return;

        if (!buildingPiece.transform.IsChildOf(buildingPiece.buildingStructure))
            return;

        buildingPiece.DetachFromStructure();
        buildingPiece = null;
    }
}