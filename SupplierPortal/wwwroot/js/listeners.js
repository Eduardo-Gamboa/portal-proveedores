let outsideClickListener;

/**
 * Registra un listener para cerrar el menu de perfil.
 * @param {any} dotNetHelper
 * @param {any} containerId
 */
window.registerOutsideClick = (dotNetHelper, containerId) => {
    const container = document.getElementById(containerId);

    outsideClickListener = (event) => {
        if (!container.contains(event.target)) {
            dotNetHelper.invokeMethodAsync('ToggleProfileMenu');
        }
    };

    document.addEventListener('click', outsideClickListener);
};

/**
 * Remueve el listener para cerrar el menu de perfil.
 */
window.unregisterOutsideClick = () => {
    if (outsideClickListener) {
        document.removeEventListener('click', outsideClickListener);
        outsideClickListener = null;
    }
};