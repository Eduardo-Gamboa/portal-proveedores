using SupplierPortal.Abstractions.Models;

namespace SupplierPortal.Components.Layout.Components
{
    public partial class NotificationsComponent
    {
        private List<Notifications> notificacionesList = new List<Notifications>();
        private HashSet<string> expandedCards = new();
        private string errorMessage = string.Empty;
        protected override async Task OnInitializedAsync()
        {
            try
            {
                notificacionesList = await notificaciones.ObtenerNotificaciones();
                if (notificacionesList == null)
                    notificacionesList = new List<Notifications>();
                await base.OnInitializedAsync();

            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }
        private void ToggleExpand(string gcs_Folio)
        {
            try
            {
                if (expandedCards.Contains(gcs_Folio))
                {
                    expandedCards.Remove(gcs_Folio);
                }
                else
                {
                    expandedCards.Add(gcs_Folio);
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }
    }
}
