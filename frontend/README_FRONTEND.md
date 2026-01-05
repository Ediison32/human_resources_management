# TalentoPlus - Frontend (Next.js)

Este es el módulo de frontend para el sistema de gestión de empleados **TalentoPlus**. Está construido utilizando las tecnologías más modernas para ofrecer una experiencia de usuario fluida, segura y visualmente atractiva.

## 🚀 Tecnologías Principales

- **Next.js 15 (App Router)**: Framework de React para producción con renderizado optimizado.
- **TypeScript**: Programación robusta con tipado estático.
- **Tailwind CSS**: Estilizado moderno y responsivo basado en utilidades.
- **Lucide React**: Set de iconos elegantes y consistentes.
- **Axios**: Cliente HTTP para comunicación con la API .NET.
- **Zod + React Hook Form**: Validación de formularios de alto rendimiento.
- **TanStack Query (React Query)**: Gestión eficiente del estado del servidor y caché.
- **Framer Motion**: Animaciones fluidas y micro-interacciones.

## 📂 Estructura del Proyecto

La estructura sigue patrones profesionales de escalabilidad:

```text
frontend/
├── app/               # Rutas de la aplicación (App Router)
├── components/        # Componentes de React
│   ├── ui/            # Componentes base (Botones, Inputs, etc.)
│   └── layout/        # Componentes de estructura (Navbar, Sidebar)
├── lib/               # Configuraciones y utilidades (Axios, utils)
├── services/          # Clases para llamadas a la API (Auth, Employees)
├── types/             # Definiciones de tipos TypeScript (Interfaces)
├── hooks/             # Custom hooks para lógica reutilizable
├── context/           # Proveedores de contexto (Autenticación)
└── public/            # Archivos estáticos
```

## 🛠️ Configuración e Instalación

1.  **Instalar dependencias**:
    ```bash
    npm install
    ```

2.  **Configurar variables de entorno**:
    Crea un archivo `.env.local` en la raíz de la carpeta `frontend/`:
    ```env
    NEXT_PUBLIC_API_URL=http://localhost:5017
    ```

3.  **Ejecutar en desarrollo**:
    ```bash
    npm run dev
    ```

## 🔐 Sistema de Autenticación

El frontend utiliza **JWT (JSON Web Tokens)** para manejar la seguridad:
- Los tokens se gestionan mediante interceptores de Axios.
- Existe un `AuthContext` que mantiene el estado global del usuario.
- Las rutas del dashboard están protegidas mediante Middleware de Next.js.

---
**Desarrollado con ❤️ para TalentoPlus S.A.S.**
