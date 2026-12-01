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
    public event Action<ItemLuces> AlpulsarIngrediente;
    #endregion

    #region Atributos Privados:
    private ItemLuces _itemIngrediente;
    private Image _iconoItemIngrediente;
    private TextMeshProUGUI _descripcionIngrediente;
    private Button _botonIgrediente;
    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        _iconoItemIngrediente = transform.Find("Icono Ingrediente").GetComponentInChildren<Image>();
        _descripcionIngrediente = GetComponentInChildren<TextMeshProUGUI>();
        _botonIgrediente = GetComponent<Button>();
        _botonIgrediente.onClick.AddListener(() => AlpulsarIngrediente?.Invoke(_itemIngrediente));
    }
    #endregion

    #region Métodos Personalizados:
    public void ActivarIconoIngrediente()
    {

    }

    #endregion
}


