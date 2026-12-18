using UGizmo;
using UnityEngine;

/// <summary>
/// Draws the printable ASCII set with <see cref="UGizmos.DrawText"/> so the text atlas can be checked in the scene view.
/// </summary>
[ExecuteAlways]
public class DrawTextTest : MonoBehaviour
{
    [SerializeField] private float size = 0.35f;
    [SerializeField] private Color color = Color.white;

    private void OnEnable()
    {
        UGizmos.OnDraw += Draw;
    }

    private void OnDisable()
    {
        UGizmos.OnDraw -= Draw;
    }

    private void Draw(Camera camera)
    {
        Vector3 origin = transform.position;
        Quaternion rotation = transform.rotation;
        float line = size * 1.6f;

        UGizmos.DrawText("ABCDEFGHIJKLMNOPQRSTUVWXYZ", origin, rotation, size, color);
        UGizmos.DrawText("abcdefghijklmnopqrstuvwxyz", origin + Vector3.down * line, rotation, size, color);
        UGizmos.DrawText("0123456789", origin + Vector3.down * (line * 2f), rotation, size, Color.cyan);
        UGizmos.DrawText("!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~", origin + Vector3.down * (line * 3f), rotation, size * 0.75f, Color.yellow);
        UGizmos.DrawText("Hello, UGizmo!\nSecond line.", origin + Vector3.down * (line * 4.2f), rotation, size, new Color(0.4f, 1f, 0.5f));
        UGizmos.DrawText("Missing: \u4F60\u597D \u25A1", origin + Vector3.down * (line * 6f), rotation, size, Color.magenta);
        UGizmos.DrawDistance(origin + Vector3.down * (line * 8f), origin + new Vector3(3f, -line * 8f, 0f), Color.white);
    }
}
