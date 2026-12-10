using ItemsOrbeDeseos;
using System;
using UnityEngine;
using UnityEngine.UI;

public class BotonCompra : MonoBehaviour
{
    #region Atributos Públicos:
	public ItemLuces LuzCompra 
    { 
        get 
        {
            return _luzCompra;
        } 
        set
        {
            _luzCompra = value;  
        }
    }

	public event Action <ItemLuces> AlRealizarCompra;
    #endregion

    #region Atributos Privados:

    private ItemLuces _luzCompra;
    private Button _botonCompra;
    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        _botonCompra = GetComponent<Button>();
        _botonCompra.onClick.AddListener(() => AlRealizarCompra?.Invoke(LuzCompra));

    }
    #endregion

    #region Métodos Personalizados:

    #endregion
}
