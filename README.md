# Consola de gestión de cookies — ASP.NET MVC (System.Web)

Estos archivos proporcionan una consola web simple para ver, crear y eliminar cookies desde un proyecto ASP.NET MVC clásico (System.Web).

Archivos añadidos:

- `Controllers/CookiesController.cs` — Controller con acciones Index, Crear y Borrar. Namespace: `csAuthcookie.Controllers` (ajustalo si tu proyecto usa otro namespace).
- `Views/Cookies/Index.cshtml` — Vista Razor que muestra las cookies, formulario de creación y consola embebida.

Cómo integrar

1. Copiá `Controllers/CookiesController.cs` a la carpeta `Controllers` de tu proyecto.
2. Copiá la carpeta `Views/Cookies` al directorio `Views` de tu proyecto.
3. Asegurate de que el namespace del controller coincida con el namespace raíz de tu proyecto. Si tu proyecto usa otro namespace (por ejemplo `Web` o `MiApp`), actualizalo en el archivo `CookiesController.cs`.
4. Ejecutá la aplicación y abrí:

```
https://localhost:xxxx/Cookies
```

Notas

- Las cookies marcadas como HttpOnly (como `.ASPXAUTH` y `ASP.NET_SessionId`) no se muestran en `document.cookie`, pero sí se muestran en el backend (`Request.Cookies`).
- Las cookies de sistema listadas como protegidas en la vista no pueden borrarse desde la interfaz.
- Esta implementación es mínima y pensada para entornos de desarrollo o administración. Evitá exponerla en producción sin controles de acceso adecuados.

Extensiones recomendadas

- Añadir autorización a `CookiesController` para proteger la consola.
- Mostrar cookies de `Response` si necesitas comparar cambios después de crear/borrar.
- Serializar a JSON y usar fetch/AJAX para una experiencia SPA.
