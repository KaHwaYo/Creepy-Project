using UnityEngine;

public class EightDirectionSprite : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform targetCamera;
    [SerializeField] private Transform spritePivot;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Direction Sprites")]
    [SerializeField] private Sprite front;
    [SerializeField] private Sprite frontRight;
    [SerializeField] private Sprite right;
    [SerializeField] private Sprite backRight;
    [SerializeField] private Sprite back;
    [SerializeField] private Sprite backLeft;
    [SerializeField] private Sprite left;
    [SerializeField] private Sprite frontLeft;

    private void Awake()
    {
        if (targetCamera == null && Camera.main != null)
        {
            targetCamera = Camera.main.transform;
        }
    }

    private void LateUpdate()
    {
        if (targetCamera == null)
        {
            return;
        }

        if (spritePivot == null)
        {
            return;
        }

        if (spriteRenderer == null)
        {
            return;
        }

        UpdateDirectionSprite();
        BillboardToCamera();
    }

    private void UpdateDirectionSprite()
    {
        Vector3 directionToCamera = targetCamera.position - transform.position;
        directionToCamera.y = 0f;

        if (directionToCamera.sqrMagnitude < 0.001f)
        {
            return;
        }

        directionToCamera.Normalize();

        float angle = Vector3.SignedAngle(transform.forward, directionToCamera, Vector3.up);

        Sprite selectedSprite = GetSpriteByAngle(angle);

        if (selectedSprite != null)
        {
            spriteRenderer.sprite = selectedSprite;
        }
    }

    private Sprite GetSpriteByAngle(float angle)
    {
        if (angle >= -22.5f && angle < 22.5f)
        {
            return front;
        }
        else if (angle >= 22.5f && angle < 67.5f)
        {
            return frontRight;
        }
        else if (angle >= 67.5f && angle < 112.5f)
        {
            return right;
        }
        else if (angle >= 112.5f && angle < 157.5f)
        {
            return backRight;
        }
        else if (angle >= 157.5f || angle < -157.5f)
        {
            return back;
        }
        else if (angle >= -157.5f && angle < -112.5f)
        {
            return backLeft;
        }
        else if (angle >= -112.5f && angle < -67.5f)
        {
            return left;
        }
        else
        {
            return frontLeft;
        }
    }

    private void BillboardToCamera()
    {
        Vector3 direction = spritePivot.position - targetCamera.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
        {
            return;
        }

        spritePivot.rotation = Quaternion.LookRotation(direction);
    }
}
