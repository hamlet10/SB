import { createContext, useCallback, useContext, useEffect, useMemo, useState } from 'react';
import type { ReactNode } from 'react';
import { almacenSesion, EVENTO_SESION_EXPIRADA } from '../api/clienteHttp';
import { servicioAutenticacion } from '../api/servicios';
import type { Usuario } from '../tipos/modelos';

const ROL_ADMINISTRADOR = 'Administrador';

interface ValorContextoAutenticacion {
  usuario: Usuario | null;
  estaAutenticado: boolean;
  esAdministrador: boolean;
  iniciarSesion: (nombreUsuario: string, contrasena: string) => Promise<void>;
  cerrarSesion: () => void;
}

const ContextoAutenticacion = createContext<ValorContextoAutenticacion | undefined>(undefined);

function leerUsuarioAlmacenado(): Usuario | null {
  const usuarioSerializado = almacenSesion.obtenerUsuario();

  if (!usuarioSerializado || !almacenSesion.obtenerToken()) {
    return null;
  }

  try {
    return JSON.parse(usuarioSerializado) as Usuario;
  } catch {
    return null;
  }
}

/**
 * Mantiene la sesion del usuario y la comparte con toda la aplicacion.
 * Si la API rechaza el token, la sesion se cierra automaticamente.
 */
export function ProveedorAutenticacion({ children }: { children: ReactNode }) {
  const [usuario, establecerUsuario] = useState<Usuario | null>(leerUsuarioAlmacenado);

  const cerrarSesion = useCallback(() => {
    almacenSesion.limpiar();
    establecerUsuario(null);
  }, []);

  const iniciarSesion = useCallback(async (nombreUsuario: string, contrasena: string) => {
    const respuesta = await servicioAutenticacion.iniciarSesion(nombreUsuario, contrasena);

    almacenSesion.guardarToken(respuesta.token);
    almacenSesion.guardarUsuario(JSON.stringify(respuesta.usuario));
    establecerUsuario(respuesta.usuario);
  }, []);

  useEffect(() => {
    window.addEventListener(EVENTO_SESION_EXPIRADA, cerrarSesion);
    return () => window.removeEventListener(EVENTO_SESION_EXPIRADA, cerrarSesion);
  }, [cerrarSesion]);

  const valor = useMemo<ValorContextoAutenticacion>(
    () => ({
      usuario,
      estaAutenticado: usuario !== null,
      esAdministrador: usuario?.rol === ROL_ADMINISTRADOR,
      iniciarSesion,
      cerrarSesion,
    }),
    [usuario, iniciarSesion, cerrarSesion],
  );

  return <ContextoAutenticacion.Provider value={valor}>{children}</ContextoAutenticacion.Provider>;
}

export function usarAutenticacion(): ValorContextoAutenticacion {
  const contexto = useContext(ContextoAutenticacion);

  if (!contexto) {
    throw new Error('usarAutenticacion debe usarse dentro de ProveedorAutenticacion.');
  }

  return contexto;
}
