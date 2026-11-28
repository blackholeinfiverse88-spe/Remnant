
using UnityEngine;
using UnityEngine.UI;

public class RotatingPuzzleTile : MonoBehaviour
{
    public RotationPuzzleManager puzzleManager;
    public Button button;
    public RectTransform imageToRotate;

    private int rotationStep = 0;

    public int RotationStep => rotationStep;

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (imageToRotate == null)
        {
            Image img = GetComponentInChildren<Image>(true);

            if (img != null)
                imageToRotate = img.rectTransform;
        }
    }

    private void OnEnable()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(RotateTile);
            button.onClick.AddListener(RotateTile);
        }
    }

    private void OnDisable()
    {
        if (button != null)
            button.onClick.RemoveListener(RotateTile);
    }

    public void RandomizeRotation()
    {
        rotationStep = Random.Range(0, 4);
        ApplyRotation();
    }

    public void RotateTile()
    {
        if (puzzleManager == null || puzzleManager.IsSolved)
            return;

        if (!puzzleManager.clueRead)
            return;

        rotationStep = (rotationStep + 1) % 4;

        ApplyRotation();

        Debug.Log(
            name + " | Clicked | Step: " + rotationStep +
            " | Angle: " + (rotationStep * 90) + " degrees"
        );

        puzzleManager.CheckPuzzle();
    }

    private void ApplyRotation()
    {
        if (imageToRotate == null)
            return;

        imageToRotate.localRotation =
            Quaternion.Euler(0f, 0f, rotationStep * -90f);
    }

    public bool IsCorrect()
    {
        return rotationStep == 0;
    }
}
