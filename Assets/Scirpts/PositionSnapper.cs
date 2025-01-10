using System;
using UnityEngine;

public class PositionSnapper
{
    private const float SPACING = 0.5f;

    public Vector2[] GetSnappingPointsRelativeTo(Vector2 point)
    {
        // vertical size equals horizontal size (it's a square of points)
        int horizontalSize = (int)(1 / SPACING) + 1;
        Vector2[] snappingPoints = new Vector2[horizontalSize * horizontalSize];

        point.x = Mathf.Floor(point.x);
        point.y = Mathf.Floor(point.y);

        Vector2 originPoint = new Vector2(point.x, point.y);

        snappingPoints[0] = originPoint;

        for (int i = 0; i < horizontalSize; i++)
        {
            for (int j = 0; j < horizontalSize; j++)
            {
                int index = j + (i * horizontalSize);
                snappingPoints[index] = new Vector2(originPoint.x + SPACING * j, originPoint.y + SPACING * i);
            }
        }

        return snappingPoints;
    }

    public Vector2 CalculateClosestSnappingPoint(Vector2 point)
    {
        var snappingPoints = GetSnappingPointsRelativeTo(point);
        float minSqrMagnitude = (snappingPoints[0] - point).sqrMagnitude;
        Vector2 closestSnappingPoint = snappingPoints[0];

        for (int i = 1; i < snappingPoints.Length; i++)
        {
            float dstSqrMagnitude = (snappingPoints[i] - point).sqrMagnitude;

            if (dstSqrMagnitude < minSqrMagnitude)
            {
                minSqrMagnitude = dstSqrMagnitude;
                closestSnappingPoint = snappingPoints[i];
            }
        }

        return closestSnappingPoint;
    }
}
