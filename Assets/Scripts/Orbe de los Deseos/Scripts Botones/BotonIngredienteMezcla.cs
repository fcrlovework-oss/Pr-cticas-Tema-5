using ItemsOrbeDeseos;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BotonIngredientesMezcla : MonoBehaviour
{
    #region Atributos Públicos:
    public ItemLuces ItemIngrediente
    {
        get
        {
            return _itemIngrediente;

        }
        set
        {
            _itemIngrediente = value;
            if (ItemIngrediente != null)
            {
                _iconoItemIngrediente.enabled = true;
                _iconoItemIngrediente.sprite = _itemIngrediente.IconoMezcla;
                _descripcionIngrediente.text = _itemIngrediente.Nombre;
            }
            else
            {
                _iconoItemIngrediente.enabled = false;
                _iconoItemIngrediente.sprite = null;
                _descripcionIngrediente.text = "Ingrediente";
            }

        }
    }
    public event Action <BotonIngredientesMezcla, BotonIngrediente> AlpulsarIngredienteMezcla;
    #endregion

    #region Atributos Privados:
    private ItemLuces _itemIngrediente;
    private Image _iconoItemIngrediente;
    private TextMeshProUGUI _descripcionIngrediente;
    private Button _botonIgrediente;
    private BotonIngrediente _itemPanelIngredientes;
    private BotonIngredientesMezcla _botonMezcla;
    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        _iconoItemIngrediente = transform.Find("Icono Ingrediente").GetComponentInChildren<Image>();
        _descripcionIngrediente = GetComponentInChildren<TextMeshProUGUI>();
        _botonIgrediente = GetComponent<Button>();
        _botonMezcla = GetComponent<BotonIngredientesMezcla>();
        _botonIgrediente.onClick.AddListener(() => AlpulsarIngredienteMezcla?.Invoke(_botonMezcla, _itemPanelIngredientes));
    }
    #endregion

    #region Métodos Personalizados:
    public void VincularPanelIngrente(BotonIngrediente botonItemPanelItem)
    {
        _itemPanelIngredientes = botonItemPanelItem;
    }

    #endregion
}


