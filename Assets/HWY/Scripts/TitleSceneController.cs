using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class TitleSceneController : MonoBehaviour
{
    public void StartGame() => SceneManager.LoadScene("GameScene");
}
