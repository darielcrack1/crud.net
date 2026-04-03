const API = "http://localhost:5115/api/producto";


async function obtener() {
    const res = await fetch(API);
    const data = await res.json();

    const lista = document.getElementById("lista");
    lista.innerHTML = "";

    data.forEach(p => {
        lista.innerHTML += `
            <li>
                ${p.nombre} - ${p.precio}
                <button onclick="editar(${p.id}, '${p.nombre}', ${p.precio})">Editar</button>
                <button onclick="eliminar(${p.id})">Eliminar</button>
            </li>
        `;
    });
}


async function guardar() {
    const id = document.getElementById("id").value;
    const nombre = document.getElementById("nombre").value;
    const precio = document.getElementById("precio").value;

    if (id) {
        
        await fetch(`${API}/${id}`, {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ id, nombre, precio })
        });
    } else {
        
        await fetch(API, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ nombre, precio })
        });
    }

    limpiar();
    obtener();
}


function editar(id, nombre, precio) {
    document.getElementById("id").value = id;
    document.getElementById("nombre").value = nombre;
    document.getElementById("precio").value = precio;
}


async function eliminar(id) {
    await fetch(`${API}/${id}`, { method: "DELETE" });
    obtener();
}


function cancelar() {
    limpiar();
}


function limpiar() {
    document.getElementById("id").value = "";
    document.getElementById("nombre").value = "";
    document.getElementById("precio").value = "";
}


obtener();