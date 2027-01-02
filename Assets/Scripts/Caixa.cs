// DECLARACAO DE IA: este ficheiro contem codigo escrito com o Claude (Anthropic) em 29/12/2026.
using TMPro;
using UnityEngine;

public enum Zona { Azul, Vermelho, Verde }

[RequireComponent(typeof(Rigidbody))]
public class Caixa : MonoBehaviour
{
    public Zona zona;
    public int numero = 1;
    public TMP_Text etiqueta;

    Vector3 posicaoInicial;
    Quaternion rotacaoInicial;
    Rigidbody corpo;
    Collider colisor;

    public string Codigo => $"{zona} {numero:00}";

    void Awake()
    {
        corpo = GetComponent<Rigidbody>();
        colisor = GetComponent<Collider>();
        posicaoInicial = transform.position;
        rotacaoInicial = transform.rotation;

        Color cor = zona == Zona.Azul ? Color.blue : zona == Zona.Vermelho ? Color.red : Color.green;
        GetComponent<Renderer>().material.color = cor;
        if (etiqueta != null) etiqueta.text = numero.ToString("00");
    }

    public void Pegar(Transform mao)
    {
        corpo.isKinematic = true;
        colisor.enabled = false;
        transform.SetParent(mao);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void Largar()
    {
        transform.SetParent(null);
        colisor.enabled = true;
        corpo.isKinematic = false;
    }

    // Depois de entregue, volta à prateleira
    public void Repor()
    {
        Largar();
        corpo.linearVelocity = Vector3.zero;
        corpo.angularVelocity = Vector3.zero;
        transform.SetPositionAndRotation(posicaoInicial, rotacaoInicial);
    }
}
