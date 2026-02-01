namespace Maui_Showcase.Services.Interfaces
{
    public interface INavigationService
    {
        #region External

        public Task NavigateToRegisterPage();
        public Task NavigateBack();

        #endregion

        #region Internal

        public void Login();

        #endregion
    }
}
