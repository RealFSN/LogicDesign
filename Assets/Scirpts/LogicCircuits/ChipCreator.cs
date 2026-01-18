using System.Collections;
using System.Xml.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.TextCore;

namespace Assets.Scirpts.LogicCircuits
{
    public class ChipCreator
    {
        private GameObject _inputSocketPrefab;
        private GameObject _outputSocketPrefab;

        private const float MARGIN = 0.25f;

        private const float MIN_WIDTH = 3f;
        private const float MIN_HEIGHT = 1f;

        private const float SPACING = 0.5f;

        private const float SOCKET_SIZE = 0.5f;

        public ChipCreator(GameObject inputSocketPrefab, GameObject outputSocketPrefab)
        {
            _inputSocketPrefab = inputSocketPrefab;
            _outputSocketPrefab = outputSocketPrefab;
        }

        public GameObject CreateChip(string name, int numOfInputs, int numOfOutputs, Color bodyColor)
        {
            // create the root game object (parent of all other objects)
            GameObject rootObj = new GameObject(name);

            // create Title text
            GameObject titleTxt = new GameObject("Title",
                typeof(RectTransform),
                typeof(MeshRenderer),
                typeof(TextMeshPro));

            titleTxt.transform.parent = rootObj.transform;

            TextMeshPro textMeshPro = titleTxt.GetComponent<TextMeshPro>();
            textMeshPro.color = Color.white;
            textMeshPro.text = name;
            textMeshPro.fontSize = 8;
            textMeshPro.fontWeight = FontWeight.Bold;
            textMeshPro.fontStyle = FontStyles.UpperCase;
            textMeshPro.horizontalAlignment = HorizontalAlignmentOptions.Center;
            textMeshPro.verticalAlignment = VerticalAlignmentOptions.Middle;
            textMeshPro.overflowMode = TextOverflowModes.Overflow;
            textMeshPro.margin = new Vector4(0.25f, 0f, 0.25f, 0f);
            float width = Mathf.Ceil(textMeshPro.preferredWidth);
            int largerNumOfSockets = Mathf.Max(numOfInputs, numOfOutputs); 

            float height = 2 * MARGIN + SPACING * (largerNumOfSockets - 1) + SOCKET_SIZE * largerNumOfSockets;

            var titleRect = titleTxt.GetComponent<RectTransform>();
            titleRect.localPosition = Vector2.zero;
            titleRect.sizeDelta = new Vector2(width, height);

            // create the body of the object
            GameObject body = new GameObject("Body", typeof(SpriteRenderer), typeof(LayeringSystem));
            body.transform.parent = rootObj.transform;
            SpriteRenderer renderer = body.GetComponent<SpriteRenderer>();
            renderer.color = bodyColor;

            // set up highlight object
            GameObject highlightObj = new GameObject("Highlight", typeof(SpriteRenderer));
            highlightObj.transform.parent = rootObj.transform;
            float highlightWidth = width + 1;
            float highlightHeight = height + 1;
            highlightObj.transform.localScale = new Vector3(highlightWidth, highlightHeight, 1);

            return body;
        }
    }
}