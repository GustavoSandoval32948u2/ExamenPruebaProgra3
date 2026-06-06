const API = "https://localhost:7246/api";

let pagina = 1;

async function crearCliente() {
    const cliente = {
        nombre: document.getElementById("clienteNombre").value,
        direccion: document.getElementById("clienteDireccion").value
    };

    await fetch(`${API}/Cliente`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(cliente)
    });

    cargarClientes();
}

async function cargarClientes() {
    const res = await fetch(`${API}/Cliente`);
    const data = await res.json();

    document.getElementById("clientes").innerHTML =
        data.map(c => `<p>${c.id} - ${c.nombre}</p>`).join("");
}

function getPaquete() {
    return {
        descripcion: document.getElementById("descripcion").value,
        peso: parseFloat(document.getElementById("peso").value),
        clienteId: parseInt(document.getElementById("clienteId").value)
    };
}

async function crearSync() {
    await fetch(`${API}/Paquete/sync`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(getPaquete())
    });

    loadPaquetes(1);
}

async function crearAsync() {
    await fetch(`${API}/Paquete/async`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(getPaquete())
    });

    loadPaquetes(1);
}

async function cargarPaquetes() {
    const res = await fetch(`${API}/Paquete`);
    const data = await res.json();

    document.getElementById("paquetes").innerHTML =
        data.map(p =>
            `<p>
                ${p.id} - ${p.descripcion}
                | Cliente: ${p.cliente?.nombre ?? p.clienteId}
                | Estado: ${p.estado}
            </p>`
        ).join("");
}

async function cargarReportes() {
    const res = await fetch(`${API}/Paquete/reportes`);
    const data = await res.json();

    document.getElementById("reportes").innerHTML = `
        <p>Total: ${data.total}</p>
        <p>Pendientes: ${data.pendientes}</p>
        <p>En tránsito: ${data.transito}</p>
        <p>Entregados: ${data.entregados}</p>
    `;
}

async function loadPaquetes(page = 1) {
    pagina = page;

    const res = await fetch(`${API}/Paquete?page=${page}&pageSize=5`);
    const result = await res.json();

    const tbody = document.querySelector("#tablaPaquetes tbody");

    if (!tbody) return;

    tbody.innerHTML = "";

    const paquetes = Array.isArray(result)
        ? result
        : (result.data ?? []);

    paquetes.forEach(p => {
        tbody.innerHTML += `
            <tr>
                <td>${p.id}</td>
                <td>${p.descripcion}</td>
                <td>${p.peso}</td>
                <td>${p.cliente?.nombre ?? ""}</td>
                <td>${p.estado}</td>
                <td>${new Date(p.fechaCreacion).toLocaleString()}</td>
                <td>
                    <button onclick="editar(${p.id}, '${p.descripcion}', ${p.peso}, '${p.estado}')">✏️</button>
                    <button onclick="eliminar(${p.id})">🗑️</button>
                </td>
            </tr>
        `;
    });

    document.getElementById("paginaActual").innerText =
        `${result.page ?? page} / ${result.totalPages ?? "?"}`;
}

function nextPage() {
    loadPaquetes(pagina + 1);
}

function prevPage() {
    if (pagina > 1) loadPaquetes(pagina - 1);
}

async function guardarEdicion() {
    const id = document.getElementById("editId").value;

    const dto = {
        descripcion: document.getElementById("editDescripcion").value,
        peso: parseFloat(document.getElementById("editPeso").value),
        clienteId: parseInt(document.getElementById("editClienteId").value),
        estado: document.getElementById("editEstado").value,
        fechaCreacion: new Date().toISOString()
    };

    await fetch(`${API}/Paquete/${id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(dto)
    });

    cerrarModal();
    loadPaquetes(pagina);
}

function cerrarModal() {
    document.getElementById("modal").style.display = "none";
}


async function eliminar(id) {
    if (!confirm("¿Eliminar paquete?")) return;

    await fetch(`${API}/Paquete/${id}`, {
        method: "DELETE"
    });

    loadPaquetes(pagina);
}

window.editar = function (id, descripcion, peso, estado, clienteId) {
    document.getElementById("editId").value = id;
    document.getElementById("editDescripcion").value = descripcion;
    document.getElementById("editPeso").value = peso;
    document.getElementById("editEstado").value = estado;
    document.getElementById("editClienteId").value = clienteId ?? "";

    document.getElementById("modal").style.display = "block";
}

cargarClientes();
cargarPaquetes();
loadPaquetes(1);