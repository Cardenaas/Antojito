// Sincroniza el menú de Antojito con PostgreSQL cuando la API está disponible.
// Los menús de demostración de los demás restaurantes permanecen en localStorage.
document.addEventListener('DOMContentLoaded', async () => {
    try {
        const respuesta = await fetch('/api/productos', {
            headers: { Accept: 'application/json' }
        });
        if (!respuesta.ok) return;

        const catalogo = await respuesta.json();
        if (!Array.isArray(catalogo)) return;

        const productosActuales = window.getProductos();
        const idsPostgres = new Set(catalogo.map(producto => Number(producto.id)));
        const productosDeMuestra = productosActuales.filter(producto =>
            Number(producto.restauranteId || 1) !== 1
            || !idsPostgres.has(Number(producto.id)));

        const productosPostgres = catalogo.map(producto => {
            const productoAnterior = productosActuales.find(item => Number(item.id) === Number(producto.id)) || {};
            return {
                ...productoAnterior,
                id: Number(producto.id),
                restauranteId: 1,
                nombre: producto.nombre,
                categoria: producto.categoria,
                precio: Number(producto.precioAntes || producto.precio),
                disponible: Boolean(producto.disponible),
                emoji: productoAnterior.emoji || '🍽️',
                desc: producto.descripcion || '',
                adiciones: Array.isArray(producto.adiciones) ? producto.adiciones : [],
                descuento: Number(producto.descuento) || 0,
                combo: producto.combo || ''
            };
        });

        localStorage.setItem('antojito_productos', JSON.stringify([...productosPostgres, ...productosDeMuestra]));
        if (typeof window.renderProductos === 'function') window.renderProductos();
    } catch (error) {
        // Si no hay PostgreSQL disponible, la pantalla conserva el catálogo demo.
        console.info('PostgreSQL no está disponible; se conserva el menú de demostración.', error);
    }
});
