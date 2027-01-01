// DECLARACAO DE IA: este ficheiro contem codigo escrito com o Claude (Anthropic).
// Datas: 29/12/2026 e 01/01/2027.
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GestorJogo : MonoBehaviour
{
    [Header("Fila")]
    public Transform[] clientes;              // o primeiro é quem está ao balcão
    public float espacoNaFila = 1.1f;
    public float distanciaSaida = 6f;
    public Vector3 direcaoSaida = Vector3.left; // direita do jogador
    public TMP_Text balao;
    public TMP_Text textoPontos;
    public TMP_Text textoFeedback;
    public TMP_Text textoTempo;
    public float paciencia = 30f;      // segundos que o cliente espera
    public float velocidadeSaida = 4f;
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

    const string ChaveRecorde = "Recorde";
    float tempoRonda;
    bool terminou;
    public bool Terminou => terminou;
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
    List<Transform> fila;

    void Start()
    {
        caixas = FindObjectsByType<Caixa>(FindObjectsSortMode.None);
        textoFeedback.text = "";
        fila = new List<Transform>(clientes);
        posicaoBalcao = fila[0].position;
        for (int i = 0; i < fila.Count; i++) fila[i].position = LugarNaFila(i);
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

        if (tempoRestante <= 0f) ClienteDesiste();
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
        StartCoroutine(AvancarFila("Obrigado!"));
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

        int recorde = PlayerPrefs.GetInt(ChaveRecorde, 0);
        bool novoRecorde = pontos > recorde;
        if (novoRecorde)
        {
            PlayerPrefs.SetInt(ChaveRecorde, pontos);
            PlayerPrefs.Save();
        }

        textoResultados.text =
            "Fim do turno!\n\n" +
            $"Entregas certas: {certas}\n" +
            $"Entregas erradas: {erradas}\n" +
            $"Clientes que desistiram: {desistencias}\n\n" +
            $"Pontuação final: {pontos}\n" +
            (novoRecorde ? "Novo recorde!\n\n" : $"Recorde: {recorde}\n\n") +
            "[R] Jogar outra vez";
        painelResultados.SetActive(true);
    }

    Vector3 LugarNaFila(int i) => posicaoBalcao + Vector3.back * espacoNaFila * i;

    // O cliente ao balcão faz o pedido
    void NovoCliente()
    {
        pedida = caixas[Random.Range(0, caixas.Length)];
        tempoRestante = paciencia;
        balao.text = $"Encomenda:\n{pedida.Codigo}";
    }

    void ClienteDesiste()
    {
        desistencias++;
        pontos -= penalizacaoDemora;
        AtualizarPontos();
        StartCoroutine(Feedback($"Demoraste demasiado! -{penalizacaoDemora}"));
        StartCoroutine(AvancarFila(reclamacoes[Random.Range(0, reclamacoes.Length)]));
    }

    IEnumerator AvancarFila(string despedida)
    {
        pedida = null; // deixa de aceitar caixas
        textoTempo.text = "";
        balao.text = despedida;
        yield return new WaitForSeconds(1f);
        balao.text = "";

        Transform quemSai = fila[0];
        fila.RemoveAt(0);
        Vector3 saida = posicaoBalcao + direcaoSaida * distanciaSaida;

        // Um sai pela direita e os outros avançam ao mesmo tempo
        bool aMover = true;
        while (aMover)
        {
            float passo = velocidadeSaida * Time.deltaTime;
            quemSai.position = Vector3.MoveTowards(quemSai.position, saida, passo);
            aMover = quemSai.position != saida;

            for (int i = 0; i < fila.Count; i++)
            {
                fila[i].position = Vector3.MoveTowards(fila[i].position, LugarNaFila(i), passo);
                if (fila[i].position != LugarNaFila(i)) aMover = true;
            }
            yield return null;
        }

        // Quem saiu volta para o fim da fila
        quemSai.position = LugarNaFila(fila.Count);
        fila.Add(quemSai);
        NovoCliente();
    }

    IEnumerator Feedback(string mensagem)
    {
        textoFeedback.text = mensagem;
        yield return new WaitForSeconds(1.5f);
        if (textoFeedback.text == mensagem) textoFeedback.text = "";
    }

    void AtualizarPontos() => textoPontos.text = $"Pontos: {pontos}";
}