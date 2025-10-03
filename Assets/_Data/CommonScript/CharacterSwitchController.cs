using UnityEngine;

public class CharacterSwitchController : HungMonoBehaviour
{
    public PlayerMovement[] characters; 
    private int currentCharacterIndex = 0;
    private CameraFollow cameraFollow;

    protected override void Awake()
    {
        cameraFollow = Camera.main.GetComponent<CameraFollow>();
        for (int i = 0; i < characters.Length; i++)
        {
            characters[i].SetCanMove(false);
        }
        SwitchCharacter(currentCharacterIndex);
        PlayerManager.Instance.SetCurrentPlayer(characters[currentCharacterIndex].transform);
        base.Awake();
    }

    protected override void Start()
    {
        cameraFollow = Camera.main.GetComponent<CameraFollow>();
        for (int i = 0; i < characters.Length; i++)
        {
            characters[i].SetCanMove(false);
        }
        SwitchCharacter(currentCharacterIndex);
        PlayerManager.Instance.SetCurrentPlayer(characters[currentCharacterIndex].transform);
    }

    public void OnSwitchCharacter()
    {
        SwitchCharacter(currentCharacterIndex + 1);
    }

    private void SwitchCharacter(int newCharacterIndex)
    {
        if (newCharacterIndex < 0) newCharacterIndex = characters.Length - 1;
        if (newCharacterIndex >= characters.Length) newCharacterIndex = 0;

        characters[currentCharacterIndex].SetCanMove(false);

        currentCharacterIndex = newCharacterIndex;

        characters[currentCharacterIndex].SetCanMove(true);

        PlayerManager.Instance.SetCurrentPlayer(characters[currentCharacterIndex].transform);

        if (cameraFollow != null)
        {
            cameraFollow.SetTarget(characters[currentCharacterIndex].transform);
        }
    }
}
