using UnityEngine;
using TMPro;

public class StealthMode : MonoBehaviour
{
    public PhysicMovement physicMovement;
    public Transform characterSprite;
    public TMP_Text textButton;

    public float stealthSpeed = 2f;
    public float normalSpeed = 5f;
    public Vector3 stealthScale = new Vector3(1f, 0.5f, 1f);
    public Vector3 normalScale = Vector3.one;

    public bool isStealthMode { get; private set; }

    public event System.Action<bool> OnStealthModeChanged;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        changeMode(false);
    }

    public void ToggleStealthMode()
    {
        changeMode(!isStealthMode);
    }

    // Update is called once per frame
    private void changeMode(bool stealth)
    {
        isStealthMode = stealth;
        physicMovement.speed = stealth ? stealthSpeed : normalSpeed;
        characterSprite.localScale = stealth ? stealthScale : normalScale;
        
        if (textButton != null)
        {
            textButton.text = isStealthMode ? "Modo normal" : "Modo sigilo";
        }
        
        OnStealthModeChanged?.Invoke(isStealthMode);
    }
}
