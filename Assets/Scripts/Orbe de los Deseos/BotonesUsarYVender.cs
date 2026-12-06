using ItemsOrbeDeseos;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BotonesUsarYVender : MonoBehaviour
{
    #region Propiedades:
	public ItemsInventario ItemSeleccionado { get; set;}

	public event Action AlpulsarBoton;
	#endregion

	#region Campos:
	private Button _botonActual;
    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        _botonActual = GetComponent<Button>();
        _botonActual.onClick.AddListener(() => AlpulsarBoton?.Invoke());
    }
    #endregion

    #region Métodos Personalizados Públicos:
    
    #endregion
}
