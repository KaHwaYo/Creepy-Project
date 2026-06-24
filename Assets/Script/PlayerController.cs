using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private const float LaundryInteractionDistance = 12f;

    [SerializeField] private Transform laundryDoor;
    [SerializeField] private Sprite laundryPortrait;
    [Header("Laundry Dialogue Portrait")]
    [SerializeField] private Vector2 laundryPortraitSize = new Vector2(143f, 260f);
    [SerializeField] private Vector2 laundryPortraitOffset = Vector2.zero;

    private RotateToMouse rotateToMouse;
    private PlayerMove move;
    private Texture femaleTexture;
    private Rect femaleUv = new Rect(0f, 0f, 1f, 1f);
    private bool laundryDialogueOpen;
    private GUIStyle promptStyle;
    private GUIStyle roomStyle;
    private GUIStyle dialogueStyle;

    private void Awake()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        rotateToMouse = GetComponent<RotateToMouse>();
        move = GetComponent<PlayerMove>();

        GameObject doorObject = GameObject.Find("Lundry_Door");
        if (doorObject != null)
        {
            laundryDoor = doorObject.transform;
        }

        if (laundryPortrait == null)
        {
            GameObject femaleObject = GameObject.Find("creepy_female_transparent");
            SpriteRenderer renderer = femaleObject != null ? femaleObject.GetComponent<SpriteRenderer>() : null;
            if (renderer != null && renderer.sprite != null)
            {
                laundryPortrait = renderer.sprite;
            }
        }

        PreparePortraitTexture();
    }

    private void Update()
    {
        if (laundryDoor == null)
        {
            GameObject doorObject = GameObject.Find("Lundry_Door");
            laundryDoor = doorObject != null ? doorObject.transform : null;
        }

        if (Input.GetKeyDown(KeyCode.E) && (laundryDialogueOpen || IsNearLaundryDoor()))
        {
            SetLaundryDialogueOpen(!laundryDialogueOpen);
        }

        if (laundryDialogueOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            SetLaundryDialogueOpen(false);
        }

        if (laundryDialogueOpen)
        {
            return;
        }

        UpdateRotate();
        UpdateMove();
    }

    private void UpdateRotate()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        rotateToMouse.UpdateRotate(mouseX, mouseY);
    }

    private void UpdateMove()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        move.MoveTo(new Vector3(x, 0, z));
    }

    private bool IsNearLaundryDoor()
    {
        return laundryDoor != null &&
               Vector3.Distance(transform.position, laundryDoor.position) <= LaundryInteractionDistance;
    }

    private void PreparePortraitTexture()
    {
        if (laundryPortrait == null)
        {
            return;
        }

        femaleTexture = laundryPortrait.texture;
        Rect textureRect = laundryPortrait.textureRect;
        femaleUv = new Rect(
            textureRect.x / laundryPortrait.texture.width,
            textureRect.y / laundryPortrait.texture.height,
            textureRect.width / laundryPortrait.texture.width,
            textureRect.height / laundryPortrait.texture.height
        );
    }

    private void SetLaundryDialogueOpen(bool open)
    {
        laundryDialogueOpen = open;
        move.enabled = !open;

        if (open)
        {
            move.MoveTo(Vector3.zero);
        }

        Cursor.visible = open;
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
    }

    private void OnGUI()
    {
        BuildGuiStyles();

        if (laundryDialogueOpen)
        {
            DrawLaundryDialogue();
            return;
        }

        if (!IsNearLaundryDoor())
        {
            return;
        }

        Rect promptRect = new Rect(0f, Screen.height * 0.62f, Screen.width, 52f);
        DrawLabelWithShadow(promptRect, "[E] 상호작용", promptStyle);
    }

    private void BuildGuiStyles()
    {
        if (promptStyle != null)
        {
            return;
        }

        promptStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 28,
            fontStyle = FontStyle.Bold
        };
        promptStyle.normal.textColor = Color.white;

        roomStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleLeft,
            fontSize = 20,
            fontStyle = FontStyle.Bold
        };
        roomStyle.normal.textColor = Color.black;

        dialogueStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 26,
            fontStyle = FontStyle.Bold
        };
        dialogueStyle.normal.textColor = Color.black;
    }

    private void DrawLaundryDialogue()
    {
        Color previousColor = GUI.color;

        GUI.color = new Color(1f, 1f, 1f, 0.58f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);

        float topLineY = Screen.height * 0.67f;
        float bottomLineY = Screen.height * 0.92f;

        GUI.color = Color.white;
        GUI.DrawTexture(
            new Rect(0f, topLineY, Screen.width, bottomLineY - topLineY),
            Texture2D.whiteTexture
        );

        if (femaleTexture != null)
        {
            Rect portraitRect = new Rect(
                (Screen.width - laundryPortraitSize.x) * 0.5f + laundryPortraitOffset.x,
                topLineY - laundryPortraitSize.y + laundryPortraitOffset.y,
                laundryPortraitSize.x,
                laundryPortraitSize.y
            );
            GUI.DrawTextureWithTexCoords(portraitRect, femaleTexture, femaleUv, true);
        }

        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(0f, topLineY, Screen.width, 3f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(0f, bottomLineY, Screen.width, 3f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(74f, topLineY + 48f, 48f, 2f), Texture2D.whiteTexture);

        GUI.Label(new Rect(74f, topLineY + 18f, 180f, 32f), "302호", roomStyle);
        GUI.Label(
            new Rect(0f, topLineY + 42f, Screen.width, 70f),
            "아 어제일은 미안했어요",
            dialogueStyle
        );

        GUI.color = previousColor;
    }

    private void DrawLabelWithShadow(Rect rect, string text, GUIStyle style)
    {
        Color previousColor = style.normal.textColor;
        style.normal.textColor = Color.black;
        GUI.Label(new Rect(rect.x + 2f, rect.y + 2f, rect.width, rect.height), text, style);
        style.normal.textColor = Color.white;
        GUI.Label(rect, text, style);
        style.normal.textColor = previousColor;
    }
}
