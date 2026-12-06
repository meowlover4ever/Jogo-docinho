using UnityEngine;

public class InfoConsole : MonoBehaviour
{
    private SistemaNivel _sistemaNivel;
    private UltPlayer _ultPlayer;

    private int _ultimoNivel = -1;
    private bool _ultimaUltLiberada = false;
    private int _ultimasEliminacoes = -1;

    void Start()
    {
        _sistemaNivel = GetComponent<SistemaNivel>();
        _ultPlayer = GetComponent<UltPlayer>();
    }

    void Update()
    {
        bool _mudou = _sistemaNivel._nivel != _ultimoNivel
            || _ultPlayer._ultLiberada != _ultimaUltLiberada
            || _sistemaNivel._totalEliminacoes != _ultimasEliminacoes;

        if (!_mudou) return;

        _ultimoNivel = _sistemaNivel._nivel;
        _ultimaUltLiberada = _ultPlayer._ultLiberada;
        _ultimasEliminacoes = _sistemaNivel._totalEliminacoes;

        string _ult = _ultimaUltLiberada ? "SIM" : "NÃO";
        Debug.Log("Nível: " + _ultimoNivel + " | Ult liberada: " + _ult + " | Eliminações: " + _ultimasEliminacoes);
    }
}