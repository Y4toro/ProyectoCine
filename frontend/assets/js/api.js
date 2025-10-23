// === apis.js ===

// ✅ Registrar usuario
async function registrarUsuario(e) {
    const nombre = document.getElementById('nombre').value.trim();
    const apellidoPaterno = document.getElementById('apellidoPaterno').value.trim();
    const apellidoMaterno = document.getElementById('apellidoMaterno').value.trim();
    const numeroDocumento = document.getElementById('numeroDocumento').value.trim();
    const telefono = document.getElementById('telefono').value.trim();
    const fechaNacimiento = document.getElementById('fechaNacimiento').value;
    const genero = document.getElementById('genero').value;
    const email = document.getElementById('email').value.trim();
    const contrasena = document.getElementById('contrasena').value;
    const confirmarContrasena = document.getElementById('confirmarContrasena').value;

    if (contrasena !== confirmarContrasena) {
        alert("❌ Las contraseñas no coinciden.");
        return;
    }

    const url = new URL("https://localhost:7265/api/Personas/registrar");
    const params = new URLSearchParams({
        nombre,
        apellidoPaterno,
        apellidoMaterno,
        numeroDocumento,
        telefono,
        fechaNacimiento,
        genero,
        email,
        contrasena
    });
    url.search = params.toString();

    try {
        const response = await fetch(url, {
            method: "POST",
            headers: {
                "Content-Type": "application/x-www-form-urlencoded"
            }
        });

        const result = await response.json();

        if (response.ok) {
            alert("✅ Registro exitoso");
            modalRegistro.style.display = 'none';
            e.target.reset();
        } else {
            alert("❌ Error: que ha pasado " + (result.error || "Error desconocido"));
        }
    } catch (error) {
        alert("❌ Error de red: " + error.message);
    }
}

async function loginUsuario(e) {
    e.preventDefault(); // Evita que el formulario recargue la página

    const email = document.getElementById("correoLogin").value.trim();
    const contrasena = document.getElementById("contrasenaLogin").value;

    if (!email || !contrasena) {
        alert("⚠️ Por favor completa todos los campos.");
        return;
    }

    try {
        const url = new URL("https://localhost:7265/api/Cuentas/login");
        url.search = new URLSearchParams({ email, contrasena });

        const response = await fetch(url, {
            method: "POST",
            headers: { "Content-Type": "application/x-www-form-urlencoded" }
        });

        const result = await response.json();

        if (response.ok) {
            alert("✅ " + result.mensaje);
        } else {
            alert("❌ " + (result.error || "Credenciales incorrectas"));
        }
    } catch (error) {
        alert("❌ No se pudo conectar con el servidor.");
    }
}


// ✅ Cargar películas
async function cargarPeliculas() {
    const API_URL = "https://localhost:7265/api/Peliculas/obtener";
    try {
        const res = await fetch(API_URL);
        const peliculas = await res.json();
        const container = document.getElementById('peliculasContainer');
        container.innerHTML = "";

        peliculas.forEach(pelicula => {
            const div = document.createElement('div');
            div.className = 'pelicula-card';
            div.innerHTML = `
                <img src="${pelicula.imagenUrl || 'httpss://via.placeholder.com/220x300?text=Sin+Imagen'}" 
                     alt="${pelicula.titulo}">
                <div class="pelicula-info">
                    <h3>${pelicula.titulo}</h3>
                    <p class="calificacion">Calificación: ${pelicula.calificacion?.toFixed(1) || 'N/A'}/5</p>
                    <a href="#" class="btn-comprar">Comprar entradas</a>
                </div>
            `;
            container.appendChild(div);
        });

    } catch (err) {
        console.error("Error al cargar las películas:", err);
        document.getElementById("peliculasContainer").innerHTML =
            "<p style='color:red;text-align:center;'>No se pudieron cargar las películas 😢</p>";
    }
}
