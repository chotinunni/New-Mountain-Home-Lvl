using UnityEngine;

public class BusHornController : MonoBehaviour
{
    [Header("Horn Audio")]
    [SerializeField] private AudioSource hornAudio;

    [Header("Horn Settings")]
    [SerializeField] private KeyCode hornKey = KeyCode.H;

    private bool hornPressed;

    private void Update()
    {
        // Keyboard H
        if (Input.GetKeyDown(hornKey))
        {
            HornDown();
        }

        if (Input.GetKeyUp(hornKey))
        {
            HornUp();
        }
    }

    // =========================================================
    // HORN DOWN
    // =========================================================

    public void HornDown()
    {
        if (hornAudio == null)
            return;

        hornPressed = true;

        if (!hornAudio.isPlaying)
        {
            hornAudio.Play();
        }
    }

    // =========================================================
    // HORN UP
    // =========================================================

    public void HornUp()
    {
        hornPressed = false;

        if (hornAudio != null && hornAudio.isPlaying)
        {
            hornAudio.Stop();
        }
    }

    public bool IsHornPressed()
    {
        return hornPressed;
    }
}