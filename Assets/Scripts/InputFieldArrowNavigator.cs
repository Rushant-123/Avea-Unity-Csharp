using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[RequireComponent(typeof(RectTransform))]
public class InputFieldArrowNavigator : MonoBehaviour
{
    [Tooltip("Drag your arrow’s RectTransform in here")]
    public RectTransform arrowTransform;

    [Tooltip("Horizontally offset from the right edge of the field")]
    public float xOffset = -30f;

    [Tooltip("Vertically offset from the center of the field")]
    public float yOffset = 0f;

    [Header("Audio")]
    [Tooltip("Source to play navigation sounds")]
    public AudioSource sfxSource;
    [Tooltip("Sound to play when arrow moves between fields")]
    public AudioClip navigateClip;

    private List<TMP_InputField> _fields;
    private int                  _currentIndex;

    void Awake()
    {
        // grab all TMP_InputFields under this container, in sibling order
        _fields = GetComponentsInChildren<TMP_InputField>(true)
                  .OrderBy(f => f.transform.GetSiblingIndex())
                  .ToList();
    }

    void Start()
    {
        if (_fields.Count == 0 || arrowTransform == null) return;
        _currentIndex = 0;
        MoveArrowToField(_currentIndex);
        _fields[_currentIndex].ActivateInputField();
    }

    void Update()
    {
        // Tab / Shift+Tab navigation
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
                PreviousField();
            else
                NextField();

            // prevent Tab from inserting a '\t' in the field
            Event.current?.Use();
        }

        // ▼ arrow moves forward
        if (Input.GetKeyDown(KeyCode.DownArrow))
            NextField();

        // ▲ arrow moves backward
        if (Input.GetKeyDown(KeyCode.UpArrow))
            PreviousField();
    }

    /// <summary>
    /// Advance to the next field.
    /// </summary>
    public void NextField()
    {
        if (_fields.Count == 0) return;
        _currentIndex = (_currentIndex + 1) % _fields.Count;
        MoveArrowToField(_currentIndex);
        _fields[_currentIndex].ActivateInputField();
        // play navigation sound
        sfxSource?.PlayOneShot(navigateClip);
    }

    /// <summary>
    /// Go back to the previous field.
    /// </summary>
    public void PreviousField()
    {
        if (_fields.Count == 0) return;
        _currentIndex = (_currentIndex - 1 + _fields.Count) % _fields.Count;
        MoveArrowToField(_currentIndex);
        _fields[_currentIndex].ActivateInputField();
        // play navigation sound
        sfxSource?.PlayOneShot(navigateClip);
    }

    private void MoveArrowToField(int index)
    {
        var targetRT = _fields[index].GetComponent<RectTransform>();
        if (targetRT == null) return;

        // ensure arrow shares the same parent space
        if (arrowTransform.parent != targetRT.parent)
            arrowTransform.SetParent(targetRT.parent, false);

        // match anchors on the right edge, keep target's vertical anchors
        arrowTransform.anchorMin = new Vector2(1f, targetRT.anchorMin.y);
        arrowTransform.anchorMax = new Vector2(1f, targetRT.anchorMax.y);

        // pivot on left so xOffset pushes arrow left of the field
        arrowTransform.pivot = new Vector2(0f, targetRT.pivot.y);

        // set Canvas-space position
        arrowTransform.anchoredPosition = new Vector2(
            targetRT.anchoredPosition.x + xOffset,
            targetRT.anchoredPosition.y + yOffset
        );
    }
}
