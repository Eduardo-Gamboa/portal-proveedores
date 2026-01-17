/**
 * Envia una peticion HTTP al Web API para obtener una cookie de sesion.
 * @param {any} loginModel
 * @returns
 */
async function loginUser(loginModel) {
    const response = await fetch('/api/Auth/Login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(loginModel),
        credentials: 'include'
    });
    return (await response?.json()) ?? { Message: 'Error de conexion', Authorized: false };
}

/**
 * Envia una peticion HTTP al Web API para eliminar la cookie de sesion.
 * @returns
 */
async function logout() {
    const response = await fetch('/api/Auth/Logout', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: null,
        credentials: 'include'
    });
    return (await response?.json()) ?? { Message: 'Error de conexion', Authorized: false };
}