# Proceso — Seguimiento del pedido

## Trabajo realizado
Organicé la pantalla de seguimiento con el estado, las etapas del pedido, el resumen y un mapa ilustrativo.

## Framework
Elegí Bootstrap 5 para usar tarjetas y una rejilla que adapta el contenido a móvil y escritorio.

## Clases que usé
- `container`: centra y limita el ancho del contenido.
- `row` y `col-12 col-lg-*`: organizan las secciones y las adaptan a distintos tamaños.
- `card` y `card-body`: agrupan el contenido en tarjetas.
- `badge`: resalta el estado del pedido.

## Decisiones y bloqueos
Conservé los identificadores que usa el JavaScript para mostrar el pedido. El mapa es ilustrativo y no muestra la ubicación real del repartidor. Tuve que corregir dónde estaba el bloque de estado para que JavaScript interpretara sus valores.

## Revisión cruzada
Pendiente: después de comentar el PR de un compañero, escribe aquí qué observaste y por qué.

## Pendiente
Completar la revisión cruzada y confirmar la vista en móvil.
