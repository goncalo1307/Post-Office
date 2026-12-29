using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GestorJogo : MonoBehaviour
{
    public GameObject cliente;
    public TMP_Text balao;
    public TMP_Text textoPontos;
    public TMP_Text textoFeedback;
    public TMP_Text textoTempo;
    public float paciencia = 30f;      // segundos que o cliente espera
    public float velocidadeSaida = 2f;
    public int penalizacaoDemora = 5;  // pontos perdidos se o cliente desistir

    Caixa[] caixas;
    Caixa pedida;
    int pontos;

    [Header("Ronda")]
    public float duracaoRonda = 60f;
    public TMP_Text textoRelogio;
    public GameObject painelResultados;
    public TMP_Text textoResultados;
    public ControladorJogador jogador;
    public Interacao interacao;

    float tempoRonda;
    bool terminou;
    int certas, erradas, desistencias;
    readonly string[] reclamacoes =
    {
        "Que demora!\nVou-me embora!",
        "Tenho mais\nque fazer!",
        "Isto é uma\nvergonha!",
        "Volto noutro\ndia..."
    };
    float tempoRestante;
    Vector3 posicaoBalcao;

    void Start()
    {
        caixas = FindObjectsByType<Caixa>(FindObjectsSortMode.None);
        textoFeedback.text = "";
        posicaoBalcao = cliente.transform.position;
        AtualizarPontos();
        tempoRonda = duracaoRonda;
        painelResultados.SetActive(false);
        NovoCliente();
    }

    void Update()
    {
        if (terminou)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        tempoRonda -= Time.deltaTime;
        int segundos = Mathf.CeilToInt(Mathf.Max(0f, tempoRonda));
        textoRelogio.text = $"{segundos / 60}:{segundos % 60:00}";

        if (tempoRonda <= 0f)
        {
            TerminarRonda();
            return;
        }

        if (pedida == null) return; // não há ninguém à espera

        tempoRestante -= Time.deltaTime;
        textoTempo.text = $"{Mathf.CeilToInt(Mathf.Max(0f, tempoRestante))}s";
        textoTempo.color = tempoRestante <= 10f ? Color.red : Color.white;

        if (tempoRestante <= 0f) StartCoroutine(ClienteDesiste());
    }

    // Devolve true se a entrega foi aceite
    public bool Entregar(Caixa caixa)
    {
        if (pedida == null) return false; // ainda não há cliente

        if (caixa != pedida)
        {
            erradas++;
            pontos -= 5;
            AtualizarPontos();
            StartCoroutine(Feedback("Caixa errada! -5"));
            return false;
        }

        certas++;
        pontos += 10;
        AtualizarPontos();
        StartCoroutine(Feedback("Certo! +10"));
        caixa.Repor();
        StartCoroutine(TrocarCliente());
        return true;
    }

    void TerminarRonda()
    {
        terminou = true;
        pedida = null;
        StopAllCoroutines();

        // Parar o jogador
        jogador.enabled = false;
        interacao.enabled = false;
        interacao.dica.text = "";
        textoTempo.text = "";
        textoFeedback.text = "";

        textoResultados.text =
            "Fim do turno!\n\n" +
            $"Entregas certas: {certas}\n" +
            $"Entregas erradas: {erradas}\n" +
            $"Clientes que desistiram: {desistencias}\n\n" +
            $"Pontuação final: {pontos}\n\n" +
            "[R] Jogar outra vez";
        painelResultados.SetActive(true);
    }

    void NovoCliente()
    {
        pedida = caixas[Random.Range(0, caixas.Length)];
        cliente.transform.position = posicaoBalcao;
        cliente.SetActive(true);
        tempoRestante = paciencia;
        balao.text = $"Encomenda:\n{pedida.Codigo}";
    }

    IEnumerator TrocarCliente()
    {
        pedida = null;
        cliente.SetActive(false);
        yield return new WaitForSeconds(2f);
        NovoCliente();
    }

    IEnumerator ClienteDesiste()
    {
        pedida = null; // deixa de aceitar caixas
        textoTempo.text = "";
        balao.text = reclamacoes[Random.Range(0, reclamacoes.Length)];
        desistencias++;
        pontos -= penalizacaoDemora;
        AtualizarPontos();
        StartCoroutine(Feedback($"Demoraste demasiado! -{penalizacaoDemora}"));
        yield return new WaitForSeconds(2f);

        // Afasta-se do balcão
        Vector3 destino = posicaoBalcao + Vector3.back * 5f;
        while (Vector3.Distance(cliente.transform.position, destino) > 0.05f)
        {
            cliente.transform.position = Vector3.MoveTowards(
                cliente.transform.position, destino, velocidadeSaida * Time.deltaTime);
            yield return null;
        }

        StartCoroutine(TrocarCliente());
    }

    IEnumerator Feedback(string mensagem)
    {
        textoFeedback.text = mensagem;
        yield return new WaitForSeconds(1.5f);
        if (textoFeedback.text == mensagem) textoFeedback.text = "";
    }

    void AtualizarPontos() => textoPontos.text = $"Pontos: {pontos}";
}