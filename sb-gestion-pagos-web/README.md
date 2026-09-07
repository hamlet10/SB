# sb-gestion-pagos-web

Interfaz web del Sistema de Gestión de Pagos de Empleados de la Superintendencia de
Bancos. React 19 + TypeScript sobre Vite.

## Ejecución

```bash
npm install
npm run dev      # servidor de desarrollo en http://localhost:5173
npm run build    # verificación de tipos y compilación de producción en dist/
npm run preview  # sirve la compilación de producción
```

La URL de la API se configura en `.env` mediante `VITE_URL_API`
(por defecto `http://localhost:5080`). La API debe estar en ejecución.

## Estructura

```
src/
├── api/           Cliente HTTP con manejo de token y errores, y servicios por módulo
├── componentes/   Diseño principal, controles de formulario y formulario dinámico de empleados
├── contextos/     Contexto de autenticación (sesión, rol y cierre por token vencido)
├── estilos/       Hoja de estilos institucional
├── paginas/       Una página por pantalla de la aplicación
└── tipos/         Contratos de datos compartidos con la API
```

El formulario de empleados se construye a partir de los metadatos que publica
`GET /api/tipos-empleado`, de modo que un tipo de empleado nuevo aparece en pantalla sin
modificar el frontend.

La documentación completa de la solución está en el [README de la raíz](../README.md).
