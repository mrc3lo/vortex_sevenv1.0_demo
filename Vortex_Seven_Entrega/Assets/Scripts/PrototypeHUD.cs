using UnityEngine;

public class PrototypeHUD : MonoBehaviour
{
    private GUIStyle titleStyle;
    private GUIStyle bodyStyle;

    private void Awake()
    {
        titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
        bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, normal = { textColor = Color.white } };
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(18, 18, 390, 130), GUIContent.none);
        GUI.Label(new Rect(34, 28, 350, 32), "VORTEX SEVEN", titleStyle);
        GUI.Label(new Rect(34, 66, 350, 24), $"Gemas: {GameBootstrap.collectibles}/3    Vidas: {GameBootstrap.lives}", bodyStyle);
        GUI.Label(new Rect(34, 94, 360, 24), "A/D o flechas: mover   Espacio: saltar", bodyStyle);
        GUI.Label(new Rect(34, 118, 360, 24), "R: reiniciar", bodyStyle);
        GUI.Label(new Rect(18, Screen.height - 42, Screen.width - 36, 30), GameBootstrap.message, bodyStyle);
    }
}
