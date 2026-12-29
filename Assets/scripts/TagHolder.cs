using System;
using UnityEngine;

public class TagHolder : MonoBehaviour
{
    [SerializeField]
    public bool isMainObject = false;
    [SerializeField]
    public bool isPartObject = false;

    [SerializeField]
    public bool isDismantled = false;

    [SerializeField]
    public bool isSelectable = false;

    [SerializeField]
    public int partOrderNumber; // top to bottom and left to right with increasing value

    [SerializeField]
    public string partLabel = "";

    [SerializeField]
    public Char dismantleAxis = 'x'; // x and z axis are horizontal and y is vertical

    [SerializeField]
    public bool isAnswerPart = false;

    [SerializeField]
    public RuntimeBoundsHighlighterAllChildren highlighter;

    private void Start()
    {
        highlighter = GetComponent<RuntimeBoundsHighlighterAllChildren>();
        if (highlighter == null)
        {
            highlighter = gameObject.AddComponent<RuntimeBoundsHighlighterAllChildren>();

        }
        highlighter.showBounds = false;
    }

}