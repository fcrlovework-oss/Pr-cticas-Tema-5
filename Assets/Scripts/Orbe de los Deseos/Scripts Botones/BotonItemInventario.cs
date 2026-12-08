using ItemsOrbeDeseos;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BotonItemInventario : MonoBehaviour
{
    #region Atributos Públicos:
    public ItemsInventario ItemInventario
    {
        get
        {
            return _itemInventario;

        }
        set
        {
            _itemInventario = value;
            iconoBoton.sprite = _itemInventario.Icono;

        }
    }
    public event Action<ItemsInventario> AlPulsarItemInventario;
    #endregion

    #region Atributos Privados:
    private ItemsInventario _itemInventario;
    private Image iconoBoton;
    private Button _botonInventario;
    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        iconoBoton = transform.Find("IconoItem").GetComponentInChildren<Image>();
        _botonInventario = GetComponent<Button>();
        _botonInventario.onClick.AddListener(() => AlPulsarItemInventario?.Invoke(_itemInventario));
    }
    #endregion

    #region Métodos Personalizados Privado:
  
    
    #endregion
}
