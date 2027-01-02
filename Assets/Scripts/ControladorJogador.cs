// DECLARACAO DE IA: este ficheiro contem codigo escrito com o Claude (Anthropic) em 29/12/2026.
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ControladorJogador : MonoBehaviour
{
    public Transform camara;
    public float velocidade = 4f;
    public float sensibilidade = 0.1f;
    public float alturaSalto = 1f;
    public float gravidade = -15f;

    CharacterController controlador;
    float anguloVertical;
    float velocidadeVertical;

    void Awake()
    {
        controlador = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        var teclado = Keyboard.current;
        var rato = Mouse.current;
        if (teclado == null || rato == null) return;

        // Olhar com o rato
        Vector2 delta = rato.delta.ReadValue() * sensibilidade;
        transform.Rotate(0f, delta.x, 0f);
        anguloVertical = Mathf.Clamp(anguloVertical - delta.y, -80f, 80f);
        camara.localRotation = Quaternion.Euler(anguloVertical, 0f, 0f);

        // Andar com WASD
        float x = (teclado.dKey.isPressed ? 1 : 0) - (teclado.aKey.isPressed ? 1 : 0);
        float z = (teclado.wKey.isPressed ? 1 : 0) - (teclado.sKey.isPressed ? 1 : 0);
        Vector3 direcao = Vector3.ClampMagnitude(transform.right * x + transform.forward * z, 1f);

        // Saltar com a barra de espaços
        if (controlador.isGrounded)
        {
            if (velocidadeVertical < 0f) velocidadeVertical = -2f; // mantém-no colado ao chão
            if (teclado.spaceKey.wasPressedThisFrame)
                velocidadeVertical = Mathf.Sqrt(alturaSalto * -2f * gravidade);
        }

        velocidadeVertical += gravidade * Time.deltaTime;
        Vector3 movimento = direcao * velocidade + Vector3.up * velocidadeVertical;
        controlador.Move(movimento * Time.deltaTime);
    }
}