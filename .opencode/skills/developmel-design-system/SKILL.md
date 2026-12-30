---
name: developmel-design-system
description: Localizar y reutilizar componentes, tokens, estilos, temas e identidad propia de cada producto DevelopMel antes de diseñar, implementar o revisar una interfaz.
---

# DevelopMel Design System

Esta skill es un método de reutilización, **no una biblioteca UI ni una identidad universal**. No presupone Tailwind, una librería de componentes ni un framework.

## Entradas y búsqueda

Recibe producto, usuarios, objetivo, rutas, dirección visual confirmada y restricciones. Consulta la ficha aprobada del proyecto, sus instrucciones y decisiones; pregunta solo si aparece una decisión nueva.

1. Busca dentro del proyecto componentes, layouts, CSS/tokens, temas, iconos, fuentes, validadores, formularios, utilidades de estado y pruebas reutilizables.
2. Revisa convenciones y patrones de sus páginas cercanas. Usa un inventario acotado: capacidad → ruta existente → forma de reutilización → carencia comprobada.
3. En este workspace existen `projects/DevelopMel.Restauracion.Web/src/components/` y `src/app/globals.css` como lugares de búsqueda, **no como catálogo global aprobado para copiar a otros clientes**. Comprueba su estado y permisos en el encargo; los repositorios hijos son independientes.
4. Para servicios backend remite a `implementer`: primero `DevelopMel.Tools` y `templates/DevelopMel.ApiTemplate`. No reimplementes autenticación o permisos en React ni dupliques lógica de dominio.

## Dirección e identidad

Si existe identidad aprobada, consérvala. Para un producto nuevo o rediseño relevante propone y confirma un brief visual compacto:

- público, tarea principal y personalidad de la marca;
- composición y jerarquía; qué elemento aporta diferenciación y por qué;
- paleta por roles semánticos, contraste y estados (no solo colores sueltos);
- familias tipográficas y licencias, escala, pesos y legibilidad;
- espaciado, ancho de contenido, densidad, radios/bordes, iconografía y uso justificado de imágenes;
- breakpoints, temas y movimiento reducido que el producto necesite.

Carga `frontend-design` cuando haga falta dirección artística. No copies sistemáticamente los mismos gradientes, tarjetas, héroes o animaciones. La originalidad no autoriza a romper accesibilidad ni a sustituir una identidad solicitada por otra.

## Reutilizar o crear

- Prefiere composición de componentes existentes y tokens semánticos a duplicar CSS o añadir variantes booleanas sin límite.
- Separa intención semántica de valores concretos. Mantén temas e identidad por producto/cliente, sin mezclar datos, marcas ni estilos entre tenants.
- Si no hay solución existente, crea el componente más local y pequeño que cumpla el caso aprobado, con estados, accesibilidad y pruebas pertinentes. Explica por qué no bastaba lo existente.
- Registra una oportunidad de extracción cuando haya reutilización real; no crees paquetes, monorepos, infraestructura de temas ni una biblioteca compartida anticipadamente.
- No añadas fuentes, paquetes, herramientas o assets remotos sin aprobación y comprobación de licencia, compatibilidad, privacidad y coste.

## Entrega y validación

Entrega inventario reutilizado, decisiones de diseño que cambiaron, archivos, comprobaciones y límites. Documenta tokens/convenciones durables en las fuentes **ya existentes** del proyecto; crea una decisión solo si la elección lo merece.

Valida API/estados de componentes, contraste, foco, responsive y consistencia con la identidad. Usa `visual-qa` para evidencia proporcional y `react-best-practices` si hay cuestiones pertinentes de rendimiento. El revisor puede usar este inventario para evaluar consistencia; no debe exigir uniformidad visual entre clientes.
