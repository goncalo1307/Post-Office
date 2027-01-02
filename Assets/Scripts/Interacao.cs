// DECLARACAO DE IA: este ficheiro contem codigo escrito com o Claude (Anthropic) em 29/12/2026.
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Colocar na câmara
public class Interacao : MonoBehaviour
{
    public Transform mao;
    public float alcance = 2.5f;
    public TMP_Text dica;
    public GestorJogo gestor;

    Caixa naMao;

    void Update()
    {
        var teclado = Keyboard.current;
        if (teclado == null) return;
        dica.text = "";

        Caixa caixa = null;
        Balcao balcao = null;
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit alvo, alcance))
        {
            caixa = alvo.collider.GetComponent<Caixa>();
            balcao = alvo.collider.GetComponent<Balcao>();
        }

        if (naMao == null && caixa != null)
        {
            dica.text = $"[E] Pegar {caixa.Codigo}";
            if (teclado.eKey.wasPressedThisFrame)
            {
                naMao = caixa;
                naMao.Pegar(mao);
            }
        }
        else if (naMao != null)
        {
            dica.text = balcao != null ? "[E] Entregar" : "[G] Largar";

            if (balcao != null && teclado.eKey.wasPressedThisFrame)
            {
                if (gestor.Entregar(naMao)) naMao = null;
            }
            else if (teclado.gKey.wasPressedThisFrame)
            {
                naMao.Largar();
                naMao = null;
            }
        }
    }
}
