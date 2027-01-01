// DECLARACAO DE IA: ficheiro escrito com o Claude (Anthropic) em 01/01/2027.
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuPausa : MonoBehaviour
{
    public GameObject painel;
    public ControladorJogador jogador;
    public Interacao interacao;
    public GestorJogo gestor;

    bool emPausa;

    void Start()
    {
        Time.timeScale = 1f; // o valor mantem-se quando a cena recomeca
        painel.SetActive(false);
    }

    void Update()
    {
        var teclado = Keyboard.current;
        if (teclado == null || gestor.Terminou) return;

        if (teclado.escapeKey.wasPressedThisFrame || teclado.pKey.wasPressedThisFrame)
            DefinirPausa(!emPausa);
        else if (emPausa && teclado.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void DefinirPausa(bool pausar)
    {
        emPausa = pausar;
        painel.SetActive(pausar);
        Time.timeScale = pausar ? 0f : 1f;

        // A camara nao depende do tempo, por isso os scripts tambem param
        jogador.enabled = !pausar;
        interacao.enabled = !pausar;
        interacao.dica.text = "";

        Cursor.lockState = pausar ? CursorLockMode.None : CursorLockMode.Locked;
    }
}
