
using System;
using TMPro;

namespace ItemsOrbeDeseos
{
    public interface IUsarItemOrbe
    {
        #region Métodos Públicos
        public event Action<int> AlUsarElItem;
        public void Usar(TextMeshProUGUI DescripcionUso);
        #endregion
    }

    public interface IUsarItemContenedor
    {
        #region Métodos Públicos
        public void Usar_Abrir(ItemsInventario[] ItemsTotalesPartida, TextMeshProUGUI textoDescripcion);
        #endregion
    }

    public interface IVenderItemOrbe
    {
        #region Métodos Públicos
        public void Vender(TextMeshProUGUI DescripcionVenta);
        #endregion
    }
    public interface ICombinarItemOrbe
    {
        #region Métodos Públicos
        public void Combinar(BotonItemInventario[] itemsInventario, ItemsInventario itemActual, TextMeshProUGUI descripcionTexto);
        #endregion
    }
    public interface IComprar
    {
        #region Métodos Públicos
        public void Comprar();
        #endregion
    }
}

