namespace SupplierPortal.Abstractions.Models
{
    public class SelectedProvider
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Usuario { get; set; }
        public string NombreCodigo { get; set; }

        public event Action OnChange;
        public void ChangeProvider(SelectedProvider value)
        {
            Id = value.Id;
            Nombre = value.Nombre;
            Usuario = value.Usuario;
            NombreCodigo = value.NombreCodigo;
            OnChangeNotify();
        }
        private void OnChangeNotify() => OnChange?.Invoke();
    }
}
