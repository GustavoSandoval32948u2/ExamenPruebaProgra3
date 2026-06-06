import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
    vus: 20,          // usuarios virtuales
    duration: '30s',  // duración prueba
};

const BASE_URL = 'https://localhost:7246/api';

export default function () {

    // 1. GET Clientes
    let res1 = http.get(`${BASE_URL}/Cliente`);

    check(res1, {
        'clientes status 200': (r) => r.status === 200,
    });

    // 2. POST Cliente
    let payload = JSON.stringify({
        nombre: `Cliente ${Math.random()}`,
        direccion: 'Zona Test'
    });

    let res2 = http.post(`${BASE_URL}/Cliente`, payload, {
        headers: { 'Content-Type': 'application/json' },
    });

    check(res2, {
        'create cliente 200/201': (r) => r.status === 200 || r.status === 201,
    });

    sleep(1);
}