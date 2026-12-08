using ItemsOrbeDeseos;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BotonIngrediente : MonoBehaviour
{
    #region Atributos Públicos:
	public ItemLuces ItemLuz
	{
		get
		{
			return _itemLuz;

        }
		set
		{
			_itemLuz = value;
            iconoBoton.sprite = _itemLuz.Icono;
            _descripcionBoton.text = _itemLuz.Cantidad.ToString();

        }
	}
    public event Action <ItemLuces, BotonIngrediente> AlpulsarIngrediente;
	#endregion

	#region Atributos Privados:
	private ItemLuces _itemLuz;
	private Image iconoBoton;
	private TextMeshProUGUI _descripcionBoton;
    private Button _botonIgrediente;
    private BotonIngrediente _botonActual;
    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        iconoBoton = transform.Find("Icono").GetComponentInChildren<Image>();
        _descripcionBoton = GetComponentInChildren<TextMeshProUGUI>();
        _botonIgrediente= GetComponent<Button>();
        _botonActual = GetComponent<BotonIngrediente>();
        _botonIgrediente.onClick.AddListener(() =>AlpulsarIngrediente?.Invoke(_itemLuz, _botonActual));
    }
    #endregion

    #region Métodos Personalizados:
    public void ActualizarCantidad()
    {
        _descripcionBoton.text = _itemLuz.Cantidad.ToString();
    }
    #endregion
}
