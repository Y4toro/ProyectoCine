// === main.js ===

// ----- MODAL REGISTRO -----
const btnRegistro = document.getElementById('btnRegistro');
const modalRegistro = document.getElementById('modalRegistro');
const cerrarModal = document.getElementById('cerrarModal');

btnRegistro.addEventListener('click', () => {
    modalRegistro.style.display = 'flex';
});

cerrarModal.addEventListener('click', () => {
    modalRegistro.style.display = 'none';
});

window.addEventListener('click', (e) => {
    if (e.target === modalRegistro) {
        modalRegistro.style.display = 'none';
    }
});

// ----- MODAL LOGIN -----
const btnLogin = document.getElementById('btnLogin');
const modalLogin = document.getElementById('modalLogin');
const cerrarLogin = document.getElementById('cerrarLogin');

btnLogin.addEventListener('click', () => {
    modalLogin.style.display = 'flex';
});

cerrarLogin.addEventListener('click', () => {
    modalLogin.style.display = 'none';
});

window.addEventListener('click', (e) => {
    if (e.target === modalLogin) {
        modalLogin.style.display = 'none';
    }
});

// ----- EVENTOS DE FORMULARIOS -----
document.getElementById("formRegistro").addEventListener("submit", async (e) => {
    e.preventDefault();
    await registrarUsuario(e);
});

document.getElementById("formLogin").addEventListener("submit", async (e) => {
    e.preventDefault();
    await loginUsuario(e);
});

// ----- CARGAR PELÍCULAS -----
window.addEventListener("DOMContentLoaded", () => {
    cargarPeliculas();
});
